using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Application.Rules;

/// <summary>
/// Motor de reglas: recibe un evento tecnico de un equipo y decide si genera una Alarm,
/// crea Incident/Alert y registra auditoria. EventType.RECOVERY resuelve alarmas activas del equipo.
/// </summary>
public interface IAlarmEngine
{
    Task ProcessDeviceEventAsync(
        Guid deviceId,
        EventType eventType,
        Severity severity,
        string message,
        string? rawPayloadJson,
        DateTimeOffset occurredAt,
        EventType? relatedEventType = null,
        CancellationToken ct = default);

    /// <summary>
    /// Evalua reglas de umbral sobre telemetria (CPU/memoria/disco), incluyendo condiciones con
    /// duracion sostenida (ver AlarmRule.DurationMinutes). Llamado en cada ciclo de telemetria.
    /// </summary>
    Task EvaluateTelemetryThresholdsAsync(
        Guid deviceId, DateTimeOffset timestamp, double cpuPercent, double memoryPercent, double diskPercent,
        CancellationToken ct = default);
}
