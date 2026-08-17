using System.Text.Json.Serialization;

namespace VsafeMonitor.Infrastructure.Mqtt;

// Protocolo de aplicacion propio VSAFE sobre MQTT (payload JSON). No es un protocolo de
// hardware real ni de terceros. [VALIDAR CON DESARROLLO]

public record HeartbeatMessage(
    [property: JsonPropertyName("deviceSerial")] string DeviceSerial,
    [property: JsonPropertyName("timestamp")] DateTimeOffset Timestamp,
    [property: JsonPropertyName("firmwareVersion")] string? FirmwareVersion);

public record TelemetryComponentReading(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("value")] string? Value);

public record TelemetryMessage(
    [property: JsonPropertyName("deviceSerial")] string DeviceSerial,
    [property: JsonPropertyName("timestamp")] DateTimeOffset Timestamp,
    [property: JsonPropertyName("cpuPercent")] double CpuPercent,
    [property: JsonPropertyName("memoryPercent")] double MemoryPercent,
    [property: JsonPropertyName("diskPercent")] double DiskPercent,
    [property: JsonPropertyName("components")] List<TelemetryComponentReading>? Components);

public record DeviceEventMessage(
    [property: JsonPropertyName("deviceSerial")] string DeviceSerial,
    [property: JsonPropertyName("timestamp")] DateTimeOffset Timestamp,
    [property: JsonPropertyName("eventType")] string EventType,
    [property: JsonPropertyName("severity")] string Severity,
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("relatedEventType")] string? RelatedEventType = null);

public record CommandMessage(
    [property: JsonPropertyName("commandId")] Guid CommandId,
    [property: JsonPropertyName("actionType")] string ActionType,
    [property: JsonPropertyName("issuedAt")] DateTimeOffset IssuedAt);

public record CommandResultMessage(
    [property: JsonPropertyName("commandId")] Guid CommandId,
    [property: JsonPropertyName("deviceSerial")] string DeviceSerial,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("resultMessage")] string? ResultMessage,
    [property: JsonPropertyName("completedAt")] DateTimeOffset CompletedAt);

/// <summary>
/// Comando del panel de control del simulador: activa o normaliza manualmente un escenario de
/// falla en un equipo especifico. [VALIDAR CON DESARROLLO] protocolo propio, no hardware real.
/// </summary>
public record SimulateScenarioCommand(
    [property: JsonPropertyName("action")] string Action, // "ACTIVATE" | "NORMALIZE"
    [property: JsonPropertyName("eventType")] string EventType,
    [property: JsonPropertyName("severity")] string? Severity,
    [property: JsonPropertyName("durationSeconds")] int? DurationSeconds);

public static class MqttTopics
{
    public static string Heartbeat(string prefix, string deviceSerial) => $"{prefix}/{deviceSerial}/heartbeat";
    public static string Telemetry(string prefix, string deviceSerial) => $"{prefix}/{deviceSerial}/telemetry";
    public static string Event(string prefix, string deviceSerial) => $"{prefix}/{deviceSerial}/event";
    public static string Command(string prefix, string deviceSerial) => $"{prefix}/{deviceSerial}/command";
    public static string CommandResult(string prefix, string deviceSerial) => $"{prefix}/{deviceSerial}/command/result";
    public static string Simulate(string prefix, string deviceSerial) => $"{prefix}/{deviceSerial}/simulate";

    public static string HeartbeatWildcard(string prefix) => $"{prefix}/+/heartbeat";
    public static string TelemetryWildcard(string prefix) => $"{prefix}/+/telemetry";
    public static string EventWildcard(string prefix) => $"{prefix}/+/event";
    public static string CommandResultWildcard(string prefix) => $"{prefix}/+/command/result";
    public static string SimulateWildcard(string prefix) => $"{prefix}/+/simulate";
}
