using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MQTTnet;
using VsafeMonitor.Simulator.Data;
using VsafeMonitor.Simulator.Mqtt;

namespace VsafeMonitor.Simulator.Workers;

/// <summary>
/// Motor de fallas del demo: periodicamente elige un equipo sano y le inyecta una falla propia
/// de su categoria (evento tecnico), y mas tarde publica su recuperacion automatica si nadie
/// la resolvio antes via accion remota. Reproduce los pasos 5-15 del flujo de demo de forma autonoma.
/// </summary>
public class FaultInjectionWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly MqttConnectionService _mqtt;
    private readonly SimulatorOptions _options;
    private readonly ILogger<FaultInjectionWorker> _logger;
    private static readonly Random Rng = new();
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public FaultInjectionWorker(
        IServiceScopeFactory scopeFactory,
        MqttConnectionService mqtt,
        IOptions<SimulatorOptions> options,
        ILogger<FaultInjectionWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _mqtt = mqtt;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken); // dejar que el equipo aparezca online primero

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(_options.FaultInjectionIntervalSeconds));
        do
        {
            try
            {
                if (Rng.NextDouble() <= _options.FaultInjectionProbability)
                {
                    await InjectRandomFaultAsync(stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en el motor de inyeccion de fallas");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task InjectRandomFaultAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SimulatorDbContext>();

        var healthyDevices = await db.Devices.Where(d => d.ActiveFaultEventType == null).ToListAsync(ct);
        if (healthyDevices.Count == 0) return;

        var device = healthyDevices[Rng.Next(healthyDevices.Count)];
        var applicableFaults = DeviceCatalog.GetApplicableFaults(device.Category);
        if (applicableFaults.Length == 0) return;

        var faultType = applicableFaults[Rng.Next(applicableFaults.Length)];
        var severity = DeviceCatalog.GetSeverity(faultType);
        var message = DeviceCatalog.GetFriendlyMessage(faultType);

        device.ActiveFaultEventType = faultType;
        device.FaultInjectedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);

        await PublishEventAsync(device.SerialNumber, faultType, severity, message, ct);
        _logger.LogWarning("FALLA INYECTADA: {Serial} -> {FaultType} ({Severity})", device.SerialNumber, faultType, severity);

        _ = ScheduleAutoRecoveryAsync(device.SerialNumber, faultType, _options.FaultAutoRecoverSeconds, ct);
    }

    /// <summary>Activa manualmente un escenario de falla (panel de control del simulador), sin importar el catalogo por categoria.</summary>
    public async Task ActivateManualScenarioAsync(string serial, string eventType, string severity, int durationSeconds, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SimulatorDbContext>();
        var device = await db.Devices.FirstOrDefaultAsync(d => d.SerialNumber == serial, ct);
        if (device is null) return;

        var message = DeviceCatalog.GetFriendlyMessage(eventType);
        device.ActiveFaultEventType = eventType;
        device.FaultInjectedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);

        await PublishEventAsync(serial, eventType, severity, message, ct);
        _logger.LogWarning("FALLA ACTIVADA MANUALMENTE (panel de control): {Serial} -> {EventType} ({Severity}, {Duration}s)", serial, eventType, severity, durationSeconds);

        _ = ScheduleAutoRecoveryAsync(serial, eventType, durationSeconds, ct);
    }

    private async Task ScheduleAutoRecoveryAsync(string serial, string faultType, int durationSeconds, CancellationToken ct)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(durationSeconds), ct);

            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<SimulatorDbContext>();
            var device = await db.Devices.FirstOrDefaultAsync(d => d.SerialNumber == serial, ct);
            if (device is null || device.ActiveFaultEventType != faultType) return; // ya fue resuelta por una accion remota

            device.ActiveFaultEventType = null;
            device.FaultInjectedAt = null;
            await db.SaveChangesAsync(ct);

            await PublishEventAsync(serial, "RECOVERY", "NORMAL", $"Condicion normalizada automaticamente ({faultType})", ct, relatedEventType: faultType);
            _logger.LogInformation("RECUPERACION AUTOMATICA: {Serial} <- {FaultType}", serial, faultType);
        }
        catch (OperationCanceledException)
        {
            // apagado del servicio, no hacer nada
        }
    }

    public async Task ForceRecoveryAsync(string serial, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SimulatorDbContext>();
        var device = await db.Devices.FirstOrDefaultAsync(d => d.SerialNumber == serial, ct);
        if (device?.ActiveFaultEventType is null) return;

        var faultType = device.ActiveFaultEventType;
        device.ActiveFaultEventType = null;
        device.FaultInjectedAt = null;
        await db.SaveChangesAsync(ct);

        await PublishEventAsync(serial, "RECOVERY", "NORMAL", $"Condicion normalizada via accion remota ({faultType})", ct, relatedEventType: faultType);
    }

    private async Task PublishEventAsync(string serial, string eventType, string severity, string message, CancellationToken ct, string? relatedEventType = null)
    {
        var evt = new DeviceEventMessage(serial, DateTimeOffset.UtcNow, eventType, severity, message, relatedEventType);
        var json = JsonSerializer.Serialize(evt, JsonOptions);
        var mqttMessage = new MqttApplicationMessageBuilder()
            .WithTopic(MqttTopics.Event(_options.TopicPrefix, serial))
            .WithPayload(json)
            .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce)
            .Build();
        await _mqtt.Client.EnqueueAsync(mqttMessage);
        await Task.CompletedTask;
    }
}
