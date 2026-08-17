using System.Text.Json.Serialization;

namespace VsafeMonitor.Simulator.Mqtt;

// Espejo del protocolo de aplicacion propio VSAFE definido en VsafeMonitor.Infrastructure/Mqtt/MqttContracts.cs.
// Se duplica intencionalmente para mantener el simulador como agente independiente y desacoplado
// del backend (no comparten ensamblados, solo el contrato de payload JSON). [VALIDAR CON DESARROLLO]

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

/// <summary>Comando del panel de control del simulador. Ver espejo en el backend.</summary>
public record SimulateScenarioCommand(
    [property: JsonPropertyName("action")] string Action, // "ACTIVATE" | "NORMALIZE"
    [property: JsonPropertyName("eventType")] string EventType,
    [property: JsonPropertyName("severity")] string? Severity,
    [property: JsonPropertyName("durationSeconds")] int? DurationSeconds);

public static class MqttTopics
{
    public static string Heartbeat(string prefix, string serial) => $"{prefix}/{serial}/heartbeat";
    public static string Telemetry(string prefix, string serial) => $"{prefix}/{serial}/telemetry";
    public static string Event(string prefix, string serial) => $"{prefix}/{serial}/event";
    public static string CommandWildcard(string prefix) => $"{prefix}/+/command";
    public static string CommandResult(string prefix, string serial) => $"{prefix}/{serial}/command/result";
    public static string SimulateWildcard(string prefix) => $"{prefix}/+/simulate";
}
