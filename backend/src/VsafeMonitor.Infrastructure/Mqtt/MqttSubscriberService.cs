using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MQTTnet;
using VsafeMonitor.Application.Devices;
using VsafeMonitor.Application.RemoteActions;
using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Infrastructure.Mqtt;

/// <summary>
/// Suscriptor MQTT: recibe heartbeat/telemetria/eventos/resultados de comando de los equipos
/// simulados y los enruta a los servicios de aplicacion correspondientes.
/// </summary>
public class MqttSubscriberService : BackgroundService
{
    private readonly MqttClientProvider _provider;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly MqttOptions _options;
    private readonly ILogger<MqttSubscriberService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public MqttSubscriberService(
        MqttClientProvider provider,
        IServiceScopeFactory scopeFactory,
        IOptions<MqttOptions> options,
        ILogger<MqttSubscriberService> logger)
    {
        _provider = provider;
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _provider.Client.SubscribeAsync(new[]
        {
            new MqttTopicFilterBuilder().WithTopic(MqttTopics.HeartbeatWildcard(_options.TopicPrefix)).Build(),
            new MqttTopicFilterBuilder().WithTopic(MqttTopics.TelemetryWildcard(_options.TopicPrefix)).Build(),
            new MqttTopicFilterBuilder().WithTopic(MqttTopics.EventWildcard(_options.TopicPrefix)).Build(),
            new MqttTopicFilterBuilder().WithTopic(MqttTopics.CommandResultWildcard(_options.TopicPrefix)).Build(),
        });

        _provider.Client.ApplicationMessageReceivedAsync += async e =>
        {
            try
            {
                await HandleMessageAsync(e.ApplicationMessage.Topic, e.ApplicationMessage.PayloadSegment.ToArray(), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error procesando mensaje MQTT del topic {Topic}", e.ApplicationMessage.Topic);
            }
        };

        _logger.LogInformation("Suscrito a topics MQTT con prefijo {Prefix}", _options.TopicPrefix);

        // BackgroundService requiere permanecer viva; el trabajo real ocurre en el callback.
        await Task.Delay(Timeout.Infinite, stoppingToken).ContinueWith(_ => { }, TaskScheduler.Default);
    }

    private async Task HandleMessageAsync(string topic, byte[] payload, CancellationToken ct)
    {
        var json = Encoding.UTF8.GetString(payload);
        var segments = topic.Split('/');
        // vsafe/v1/{serial}/{channel}[/result]
        if (segments.Length < 4) return;
        var channel = segments[3];

        using var scope = _scopeFactory.CreateScope();

        switch (channel)
        {
            case "heartbeat":
            {
                var msg = JsonSerializer.Deserialize<HeartbeatMessage>(json, JsonOptions);
                if (msg is null) return;
                var svc = scope.ServiceProvider.GetRequiredService<IDeviceTelemetryService>();
                await svc.ProcessHeartbeatAsync(msg.DeviceSerial, msg.Timestamp, msg.FirmwareVersion, ct);
                break;
            }
            case "telemetry":
            {
                var msg = JsonSerializer.Deserialize<TelemetryMessage>(json, JsonOptions);
                if (msg is null) return;
                var svc = scope.ServiceProvider.GetRequiredService<IDeviceTelemetryService>();
                var components = msg.Components?.Select(c => new ComponentReadingInput(c.Type, c.Name, c.Status, c.Value)).ToList();
                await svc.ProcessTelemetryAsync(msg.DeviceSerial, msg.Timestamp, msg.CpuPercent, msg.MemoryPercent, msg.DiskPercent, components, ct);
                break;
            }
            case "event":
            {
                var msg = JsonSerializer.Deserialize<DeviceEventMessage>(json, JsonOptions);
                if (msg is null) return;
                if (!Enum.TryParse<EventType>(msg.EventType, ignoreCase: true, out var eventType)) return;
                if (!Enum.TryParse<Severity>(msg.Severity, ignoreCase: true, out var severity)) severity = Severity.WARNING;
                EventType? relatedEventType = null;
                if (!string.IsNullOrWhiteSpace(msg.RelatedEventType) && Enum.TryParse<EventType>(msg.RelatedEventType, ignoreCase: true, out var ret))
                    relatedEventType = ret;

                var deviceDb = scope.ServiceProvider.GetRequiredService<Persistence.VsafeDbContext>();
                var device = await deviceDb.Devices.FirstOrDefaultAsync(d => d.SerialNumber == msg.DeviceSerial, ct);
                if (device is null)
                {
                    _logger.LogWarning("Evento de equipo desconocido: {Serial}", msg.DeviceSerial);
                    return;
                }

                var engine = scope.ServiceProvider.GetRequiredService<IAlarmEngine>();
                await engine.ProcessDeviceEventAsync(device.Id, eventType, severity, msg.Message, json, msg.Timestamp, relatedEventType, ct);
                break;
            }
            case "command" when segments.Length >= 5 && segments[4] == "result":
            {
                var msg = JsonSerializer.Deserialize<CommandResultMessage>(json, JsonOptions);
                if (msg is null) return;
                var svc = scope.ServiceProvider.GetRequiredService<IRemoteActionService>();
                await svc.HandleCommandResultAsync(msg.DeviceSerial, msg.CommandId, msg.Status, msg.ResultMessage, msg.CompletedAt, ct);
                break;
            }
        }
    }
}
