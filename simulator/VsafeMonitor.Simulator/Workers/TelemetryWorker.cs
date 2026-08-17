using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MQTTnet;
using VsafeMonitor.Simulator.Data;
using VsafeMonitor.Simulator.Mqtt;

namespace VsafeMonitor.Simulator.Workers;

/// <summary>Publica heartbeat + telemetria periodica de todos los equipos simulados.</summary>
public class TelemetryWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly MqttConnectionService _mqtt;
    private readonly SimulatorOptions _options;
    private readonly ILogger<TelemetryWorker> _logger;
    private static readonly Random Rng = new();
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public TelemetryWorker(
        IServiceScopeFactory scopeFactory,
        MqttConnectionService mqtt,
        IOptions<SimulatorOptions> options,
        ILogger<TelemetryWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _mqtt = mqtt;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken); // esperar conexion MQTT inicial

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(_options.TelemetryIntervalSeconds));
        do
        {
            try
            {
                await PublishAllAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publicando telemetria");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task PublishAllAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SimulatorDbContext>();
        var devices = await db.Devices.AsNoTracking().ToListAsync(ct);
        var now = DateTimeOffset.UtcNow;

        foreach (var device in devices)
        {
            double cpu = Jitter(device.BaselineCpu, 8);
            double mem = Jitter(device.BaselineMemory, 8);
            double disk = Jitter(device.BaselineDisk, 2);

            if (device.ActiveFaultEventType == "HIGH_CPU") cpu = Rng.Next(88, 99);
            if (device.ActiveFaultEventType == "HIGH_MEMORY") mem = Rng.Next(88, 99);
            if (device.ActiveFaultEventType == "DISK_ALMOST_FULL") disk = Rng.Next(92, 99);

            var components = BuildComponents(device, cpu, mem, disk);

            var heartbeat = new HeartbeatMessage(device.SerialNumber, now, "1.0.0");
            var telemetry = new TelemetryMessage(device.SerialNumber, now, cpu, mem, disk, components);

            await PublishAsync(MqttTopics.Heartbeat(_options.TopicPrefix, device.SerialNumber), heartbeat, ct);
            await PublishAsync(MqttTopics.Telemetry(_options.TopicPrefix, device.SerialNumber), telemetry, ct);
        }

        _logger.LogInformation("Telemetria publicada para {Count} equipos", devices.Count);
    }

    private static List<TelemetryComponentReading> BuildComponents(Models.SimulatedDevice device, double cpu, double mem, double disk)
    {
        var list = new List<TelemetryComponentReading>
        {
            new("CPU", "CPU Principal", StatusFor(cpu), $"{cpu:F0}%"),
            new("MEMORY", "Memoria RAM", StatusFor(mem), $"{mem:F0}%"),
            new("DISK", "Almacenamiento", StatusFor(disk), $"{disk:F0}%")
        };

        bool faulted = device.ActiveFaultEventType is not null;
        switch (device.Category)
        {
            case "CASH_RECYCLER":
                list.Add(new("CASH_RECYCLER_MODULE", "Modulo Reciclador", faulted && device.ActiveFaultEventType == "RECYCLER_DISCONNECTED" ? "CRITICAL" : "NORMAL", faulted && device.ActiveFaultEventType == "RECYCLER_DISCONNECTED" ? "Sin respuesta" : "OK"));
                break;
            case "VAULT":
                list.Add(new("DOOR_SENSOR", "Sensor de Puerta", faulted && device.ActiveFaultEventType == "DOOR_OPEN" ? "WARNING" : "NORMAL", faulted && device.ActiveFaultEventType == "DOOR_OPEN" ? "Abierta" : "Cerrada"));
                break;
            case "KIOSK":
            case "DEPOSITOR":
                list.Add(new("PRINTER", "Impresora de Recibos", faulted && device.ActiveFaultEventType is "PRINTER_JAM" or "PRINTER_OUT_OF_PAPER" ? "DEGRADED" : "NORMAL", faulted && device.ActiveFaultEventType == "PRINTER_JAM" ? "Atascada" : faulted && device.ActiveFaultEventType == "PRINTER_OUT_OF_PAPER" ? "Sin papel" : "OK"));
                break;
        }

        return list;
    }

    private static string StatusFor(double value) => value switch
    {
        >= 90 => "CRITICAL",
        >= 80 => "DEGRADED",
        >= 70 => "WARNING",
        _ => "NORMAL"
    };

    private static double Jitter(double baseline, double range) =>
        Math.Clamp(baseline + Rng.NextDouble() * range * 2 - range, 3, 99);

    private async Task PublishAsync<T>(string topic, T payload, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(payload, JsonOptions);
        var message = new MqttApplicationMessageBuilder()
            .WithTopic(topic)
            .WithPayload(json)
            .Build();
        await _mqtt.Client.EnqueueAsync(message);
    }
}
