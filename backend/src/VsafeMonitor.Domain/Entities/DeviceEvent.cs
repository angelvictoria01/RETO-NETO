using VsafeMonitor.Domain.Common;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Domain.Entities;

/// <summary>
/// Mensaje tecnico crudo recibido del equipo (via MQTT). NO es una alarma: una AlarmRule
/// decide si este evento genera una Alarm. Ver separacion conceptual obligatoria.
/// </summary>
public class DeviceEvent : BaseEntity
{
    public Guid DeviceId { get; set; }
    public Device Device { get; set; } = default!;

    public EventType EventType { get; set; }
    public Severity Severity { get; set; }
    public string Message { get; set; } = default!;

    /// <summary>Payload MQTT original en JSON, para trazabilidad/depuracion.</summary>
    public string? RawPayloadJson { get; set; }

    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>Correlaciona evento -> alarma -> alerta -> incidente -> ticket -> auditoria.</summary>
    public Guid CorrelationId { get; set; } = Guid.NewGuid();
}
