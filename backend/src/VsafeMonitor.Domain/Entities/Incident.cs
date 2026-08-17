using VsafeMonitor.Domain.Common;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Domain.Entities;

/// <summary>Afectacion operativa que requiere seguimiento. Puede agrupar una o mas Alarm.</summary>
public class Incident : BaseEntity
{
    /// <summary>Folio legible ej. "INC-202607-0001".</summary>
    public string FolioNumber { get; set; } = default!;

    public string Title { get; set; } = default!;
    public string? Description { get; set; }

    /// <summary>Alarma que origino el incidente (puede haber otras relacionadas via IncidentAlarms).</summary>
    public Guid SourceAlarmId { get; set; }
    public Alarm SourceAlarm { get; set; } = default!;

    public Guid DeviceId { get; set; }
    public Device Device { get; set; } = default!;

    public Guid ClientId { get; set; }
    public Client Client { get; set; } = default!;

    public Guid BranchId { get; set; }
    public Branch Branch { get; set; } = default!;

    public Severity Severity { get; set; }
    public AlarmPriority Priority { get; set; } = AlarmPriority.MEDIUM;
    public IncidentStatus Status { get; set; } = IncidentStatus.OPEN;

    public Guid? AssignedToUserId { get; set; }
    public User? AssignedToUser { get; set; }

    /// <summary>Grupo de soporte responsable (ej. "Soporte Nivel 1", "Ingenieria de Campo").</summary>
    public string? SupportGroup { get; set; }

    public string? Diagnosis { get; set; }
    public string? RootCause { get; set; }
    public string? Solution { get; set; }

    public DateTimeOffset OpenedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? AcknowledgedAt { get; set; }
    public DateTimeOffset? FirstResponseAt { get; set; }
    public DateTimeOffset? ResolvedAt { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }

    public int SlaTargetMinutes { get; set; }
    public DateTimeOffset SlaDueAt { get; set; }
    public bool SlaBreached { get; set; }
    public double? ResolutionMinutes { get; set; }

    /// <summary>Suma de todas las pausas de SLA aplicadas; se resta del tiempo de resolucion efectivo.</summary>
    public double PausedMinutesTotal { get; set; }

    public Guid CorrelationId { get; set; }

    public ICollection<IncidentAlarm> IncidentAlarms { get; set; } = new List<IncidentAlarm>();
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<RemoteAction> RemoteActions { get; set; } = new List<RemoteAction>();
    public ICollection<IncidentComment> Comments { get; set; } = new List<IncidentComment>();
    public ICollection<IncidentEvidence> EvidenceItems { get; set; } = new List<IncidentEvidence>();
    public ICollection<SlaPause> SlaPauses { get; set; } = new List<SlaPause>();
}

/// <summary>Tabla puente Incident &lt;-&gt; Alarm (muchos a muchos).</summary>
public class IncidentAlarm
{
    public Guid IncidentId { get; set; }
    public Incident Incident { get; set; } = default!;

    public Guid AlarmId { get; set; }
    public Alarm Alarm { get; set; } = default!;
}

public class IncidentComment : BaseEntity
{
    public Guid IncidentId { get; set; }
    public Incident Incident { get; set; } = default!;

    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public string Comment { get; set; } = default!;
}

/// <summary>Evidencia simulada (sin carga real de archivos): descripcion y/o URL.</summary>
public class IncidentEvidence : BaseEntity
{
    public Guid IncidentId { get; set; }
    public Incident Incident { get; set; } = default!;

    public Guid UploadedByUserId { get; set; }
    public User UploadedByUser { get; set; } = default!;

    public string Description { get; set; } = default!;
    public string? Url { get; set; }
}

/// <summary>Pausa de SLA auditada (ej. espera de refaccion). El tiempo pausado no cuenta para SLA.</summary>
public class SlaPause : BaseEntity
{
    public Guid IncidentId { get; set; }
    public Incident Incident { get; set; } = default!;

    public SlaPauseReason Reason { get; set; }
    public string? Comment { get; set; }

    public Guid StartedByUserId { get; set; }
    public User StartedByUser { get; set; } = default!;
    public DateTimeOffset StartedAt { get; set; } = DateTimeOffset.UtcNow;

    public Guid? EndedByUserId { get; set; }
    public User? EndedByUser { get; set; }
    public DateTimeOffset? EndedAt { get; set; }
}
