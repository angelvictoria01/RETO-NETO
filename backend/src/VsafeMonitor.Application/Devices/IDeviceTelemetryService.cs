namespace VsafeMonitor.Application.Devices;

public record ComponentReadingInput(string Type, string Name, string Status, string? Value);

/// <summary>Aplica heartbeat/telemetria recibida por MQTT al estado del equipo en PostgreSQL.</summary>
public interface IDeviceTelemetryService
{
    Task ProcessHeartbeatAsync(string deviceSerial, DateTimeOffset timestamp, string? firmwareVersion, CancellationToken ct = default);

    Task ProcessTelemetryAsync(
        string deviceSerial,
        DateTimeOffset timestamp,
        double cpuPercent,
        double memoryPercent,
        double diskPercent,
        List<ComponentReadingInput>? components,
        CancellationToken ct = default);

    /// <summary>Recorre equipos sin heartbeat reciente y los marca OFFLINE, generando el evento correspondiente.</summary>
    Task<int> DetectOfflineDevicesAsync(CancellationToken ct = default);
}
