using VsafeMonitor.Domain.Common;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Domain.Entities;

public enum TicketServiceType
{
    REMOTE = 0,
    ON_SITE = 1,
    PREVENTIVE = 2
}

/// <summary>Registro formal de atencion de soporte, ligado a un Incident.</summary>
public class Ticket : BaseEntity
{
    /// <summary>Folio legible ej. "TCK-202607-0001".</summary>
    public string TicketNumber { get; set; } = default!;

    public Guid IncidentId { get; set; }
    public Incident Incident { get; set; } = default!;

    public string Subject { get; set; } = default!;
    public TicketStatus Status { get; set; } = TicketStatus.OPEN;
    public TicketPriority Priority { get; set; } = TicketPriority.MEDIUM;
    public TicketServiceType ServiceType { get; set; } = TicketServiceType.REMOTE;

    /// <summary>Tecnico asignado a atender el ticket.</summary>
    public Guid? AssignedToUserId { get; set; }
    public User? AssignedToUser { get; set; }

    public Guid CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = default!;

    public DateTimeOffset? ScheduledDate { get; set; }
    public DateTimeOffset? ArrivalDate { get; set; }
    public DateTimeOffset? CompletionDate { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }

    public string? Diagnosis { get; set; }
    public string? Activities { get; set; }
    public string? ResolutionNotes { get; set; }

    public Guid CorrelationId { get; set; }

    public ICollection<TicketPart> Parts { get; set; } = new List<TicketPart>();
    public ICollection<TicketEvidence> EvidenceItems { get; set; } = new List<TicketEvidence>();
}

/// <summary>Refaccion simulada usada en la atencion (sin inventario real).</summary>
public class TicketPart : BaseEntity
{
    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = default!;

    public string PartName { get; set; } = default!;
    public int Quantity { get; set; } = 1;
}

public class TicketEvidence : BaseEntity
{
    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = default!;

    public Guid UploadedByUserId { get; set; }
    public User UploadedByUser { get; set; } = default!;

    public string Description { get; set; } = default!;
    public string? Url { get; set; }
}
