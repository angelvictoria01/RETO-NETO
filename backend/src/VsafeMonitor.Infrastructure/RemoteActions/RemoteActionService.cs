using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MQTTnet;
using VsafeMonitor.Application.RealTime;
using VsafeMonitor.Application.RemoteActions;
using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Audit;
using VsafeMonitor.Infrastructure.Mqtt;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Infrastructure.RemoteActions;

/// <summary>
/// Ejecuta acciones remotas simuladas publicando un comando MQTT al equipo y procesando su
/// respuesta. [VALIDAR CON DESARROLLO] protocolo/comandos propios, no hardware real.
/// </summary>
public class RemoteActionService : IRemoteActionService
{
    private readonly VsafeDbContext _db;
    private readonly MqttClientProvider _mqtt;
    private readonly IRealtimeNotifier _notifier;
    private readonly MqttOptions _options;
    private readonly ILogger<RemoteActionService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public RemoteActionService(
        VsafeDbContext db,
        MqttClientProvider mqtt,
        IRealtimeNotifier notifier,
        IOptions<MqttOptions> options,
        ILogger<RemoteActionService> logger)
    {
        _db = db;
        _mqtt = mqtt;
        _notifier = notifier;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Guid> ExecuteAsync(ExecuteRemoteActionRequest request, CancellationToken ct = default)
    {
        var device = await _db.Devices.FirstOrDefaultAsync(d => d.Id == request.DeviceId, ct)
            ?? throw new InvalidOperationException($"Equipo {request.DeviceId} no encontrado");

        if (!Enum.TryParse<RemoteActionType>(request.ActionType, ignoreCase: true, out var actionType))
            throw new InvalidOperationException($"Tipo de accion remota invalido: {request.ActionType}");

        var action = new RemoteAction
        {
            DeviceId = device.Id,
            IncidentId = request.IncidentId,
            ActionType = actionType,
            Status = RemoteActionStatus.PENDING,
            RequestedByUserId = request.RequestedByUserId,
            RequestedAt = DateTimeOffset.UtcNow,
            CorrelationId = Guid.NewGuid()
        };
        _db.RemoteActions.Add(action);
        AuditHelper.Log(_db, "RemoteAction", action.Id, "REQUESTED", request.RequestedByUserId, action.CorrelationId, request.ActionType);
        await _db.SaveChangesAsync(ct);

        var command = new CommandMessage(action.Id, actionType.ToString(), DateTimeOffset.UtcNow);
        var payload = JsonSerializer.Serialize(command, JsonOptions);
        var topic = MqttTopics.Command(_options.TopicPrefix, device.SerialNumber);

        var message = new MqttApplicationMessageBuilder()
            .WithTopic(topic)
            .WithPayload(payload)
            .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce)
            .Build();

        await _mqtt.Client.EnqueueAsync(message);

        action.Status = RemoteActionStatus.SENT;
        action.SentAt = DateTimeOffset.UtcNow;
        AuditHelper.Log(_db, "RemoteAction", action.Id, "SENT", request.RequestedByUserId, action.CorrelationId);
        await _db.SaveChangesAsync(ct);

        await _notifier.NotifyRemoteActionUpdatedAsync(action.Id, ct);
        return action.Id;
    }

    public async Task HandleCommandResultAsync(
        string deviceSerial,
        Guid commandId,
        string status,
        string? resultMessage,
        DateTimeOffset completedAt,
        CancellationToken ct = default)
    {
        var action = await _db.RemoteActions.FirstOrDefaultAsync(a => a.Id == commandId, ct);
        if (action is null)
        {
            _logger.LogWarning("Resultado de comando para accion desconocida: {CommandId}", commandId);
            return;
        }

        action.Status = Enum.TryParse<RemoteActionStatus>(status, ignoreCase: true, out var parsed)
            ? parsed
            : RemoteActionStatus.COMPLETED;
        action.CompletedAt = completedAt;
        action.AckedAt ??= completedAt;
        action.ResultMessage = resultMessage;

        AuditHelper.Log(_db, "RemoteAction", action.Id, "COMPLETED", null, action.CorrelationId, resultMessage);
        await _db.SaveChangesAsync(ct);
        await _notifier.NotifyRemoteActionUpdatedAsync(action.Id, ct);
    }
}
