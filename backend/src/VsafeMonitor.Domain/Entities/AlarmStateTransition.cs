using VsafeMonitor.Domain.Common;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Domain.Entities;

/// <summary>Registro inmutable de cada cambio de estado de una Alarm.</summary>
public class AlarmStateTransition : BaseEntity
{
    public Guid AlarmId { get; set; }
    public Alarm Alarm { get; set; } = default!;

    public AlarmStatus FromStatus { get; set; }
    public AlarmStatus ToStatus { get; set; }

    /// <summary>Null cuando la transicion la origina el sistema (motor de reglas, cierre automatico).</summary>
    public Guid? PerformedByUserId { get; set; }
    public User? PerformedByUser { get; set; }

    public DateTimeOffset PerformedAt { get; set; } = DateTimeOffset.UtcNow;
    public string? Comment { get; set; }
    public string? Reason { get; set; }
    public string? EvidenceUrl { get; set; }
}
