using VsafeMonitor.Domain.Common;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Domain.Entities;

/// <summary>Condicion anormal detectada por una AlarmRule a partir de un DeviceEvent.</summary>
public class Alarm : BaseEntity
{
    public Guid DeviceId { get; set; }
    public Device Device { get; set; } = default!;

    public Guid AlarmRuleId { get; set; }
    public AlarmRule AlarmRule { get; set; } = default!;

    public Guid DeviceEventId { get; set; }
    public DeviceEvent DeviceEvent { get; set; } = default!;

    /// <summary>Componente afectado, si el evento origen lo identifica (ej. impresora, casete).</summary>
    public Guid? ComponentId { get; set; }
    public Component? Component { get; set; }

    /// <summary>Codigo corto copiado de AlarmRule.Code al momento de crearse (columna "Codigo" en el Centro de Alarmas).</summary>
    public string Code { get; set; } = default!;

    public Severity Severity { get; set; }
    public AlarmPriority Priority { get; set; } = AlarmPriority.MEDIUM;
    public AlarmStatus Status { get; set; } = AlarmStatus.NEW;
    public string Message { get; set; } = default!;

    public DateTimeOffset RaisedAt { get; set; } = DateTimeOffset.UtcNow;

    public Guid? AssignedToUserId { get; set; }
    public User? AssignedToUser { get; set; }

    public Guid? AcknowledgedByUserId { get; set; }
    public User? AcknowledgedByUser { get; set; }
    public DateTimeOffset? AcknowledgedAt { get; set; }

    public DateTimeOffset? ResolvedAt { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }

    /// <summary>Cuando el estado SUPPRESSED debe caducar automaticamente (silenciar por N minutos).</summary>
    public DateTimeOffset? SilencedUntil { get; set; }

    /// <summary>Si Status=DUPLICATE, referencia la alarma original.</summary>
    public Guid? DuplicateOfAlarmId { get; set; }
    public Alarm? DuplicateOfAlarm { get; set; }

    public DateTimeOffset SlaDueAt { get; set; }

    public Guid CorrelationId { get; set; }

    public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
    public ICollection<IncidentAlarm> IncidentAlarms { get; set; } = new List<IncidentAlarm>();
    public ICollection<AlarmStateTransition> Transitions { get; set; } = new List<AlarmStateTransition>();
}
