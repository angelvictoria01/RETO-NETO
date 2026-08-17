using VsafeMonitor.Domain.Common;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Domain.Entities;

/// <summary>
/// Comando remoto simulado enviado al equipo via MQTT (topic .../command) y su respuesta.
/// [VALIDAR CON DESARROLLO] protocolo/comandos propios, no hardware real.
/// </summary>
public class RemoteAction : BaseEntity
{
    public Guid DeviceId { get; set; }
    public Device Device { get; set; } = default!;

    public Guid? IncidentId { get; set; }
    public Incident? Incident { get; set; }

    public RemoteActionType ActionType { get; set; }
    public RemoteActionStatus Status { get; set; } = RemoteActionStatus.PENDING;

    public Guid RequestedByUserId { get; set; }
    public User RequestedByUser { get; set; } = default!;

    public DateTimeOffset RequestedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? SentAt { get; set; }
    public DateTimeOffset? AckedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }

    public string? ResultMessage { get; set; }
    public Guid CorrelationId { get; set; }
}
