using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Application.Incidents;
using VsafeMonitor.Application.RealTime;
using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Audit;
using VsafeMonitor.Infrastructure.Common;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Infrastructure.Incidents;

public class TicketService : ITicketService
{
    private readonly VsafeDbContext _db;
    private readonly IRealtimeNotifier _notifier;

    public TicketService(VsafeDbContext db, IRealtimeNotifier notifier)
    {
        _db = db;
        _notifier = notifier;
    }

    public async Task<Guid> CreateAsync(CreateTicketRequest request, CancellationToken ct = default)
    {
        var incident = await _db.Incidents.FirstOrDefaultAsync(i => i.Id == request.IncidentId, ct)
            ?? throw new InvalidOperationException($"Incidente {request.IncidentId} no encontrado");

        if (!Enum.TryParse<TicketPriority>(request.Priority, ignoreCase: true, out var priority))
            priority = TicketPriority.MEDIUM;
        if (!Enum.TryParse<TicketServiceType>(request.ServiceType, ignoreCase: true, out var serviceType))
            serviceType = TicketServiceType.REMOTE;

        var ticket = new Ticket
        {
            TicketNumber = FolioGenerator.Generate("TCK", DateTimeOffset.UtcNow),
            IncidentId = incident.Id,
            Subject = request.Subject,
            Status = TicketStatus.OPEN,
            Priority = priority,
            ServiceType = serviceType,
            CreatedByUserId = request.CreatedByUserId,
            AssignedToUserId = request.AssignedToUserId,
            CorrelationId = incident.CorrelationId
        };
        _db.Tickets.Add(ticket);

        AuditHelper.Log(_db, "Ticket", ticket.Id, "CREATED", request.CreatedByUserId, incident.CorrelationId, request.Subject);
        await _db.SaveChangesAsync(ct);
        await _notifier.NotifyTicketUpdatedAsync(ticket.Id, ct);
        return ticket.Id;
    }

    public async Task UpdateAsync(Guid ticketId, string? diagnosis, string? activities, Guid performedByUserId, CancellationToken ct = default)
    {
        var ticket = await LoadAsync(ticketId, ct);
        if (diagnosis is not null) ticket.Diagnosis = diagnosis;
        if (activities is not null) ticket.Activities = activities;
        if (ticket.Status == TicketStatus.OPEN) ticket.Status = TicketStatus.IN_PROGRESS;

        AuditHelper.Log(_db, "Ticket", ticket.Id, "UPDATED", performedByUserId, ticket.CorrelationId, diagnosis ?? activities);
        await FinishAsync(ticket, ct);
    }

    public async Task ScheduleAsync(Guid ticketId, DateTimeOffset scheduledDate, Guid performedByUserId, CancellationToken ct = default)
    {
        var ticket = await LoadAsync(ticketId, ct);
        ticket.ScheduledDate = scheduledDate;
        AuditHelper.Log(_db, "Ticket", ticket.Id, "SCHEDULED", performedByUserId, ticket.CorrelationId, scheduledDate.ToString("O"));
        await FinishAsync(ticket, ct);
    }

    public async Task RecordArrivalAsync(Guid ticketId, Guid performedByUserId, CancellationToken ct = default)
    {
        var ticket = await LoadAsync(ticketId, ct);
        ticket.ArrivalDate = DateTimeOffset.UtcNow;
        if (ticket.Status is TicketStatus.OPEN or TicketStatus.PENDING) ticket.Status = TicketStatus.IN_PROGRESS;
        AuditHelper.Log(_db, "Ticket", ticket.Id, "TECHNICIAN_ARRIVED", performedByUserId, ticket.CorrelationId);
        await FinishAsync(ticket, ct);
    }

    public async Task AddPartAsync(Guid ticketId, string partName, int quantity, Guid performedByUserId, CancellationToken ct = default)
    {
        var ticket = await LoadAsync(ticketId, ct);
        _db.TicketParts.Add(new TicketPart { TicketId = ticketId, PartName = partName, Quantity = quantity });
        AuditHelper.Log(_db, "Ticket", ticket.Id, "PART_ADDED", performedByUserId, ticket.CorrelationId, $"{partName} x{quantity}");
        await FinishAsync(ticket, ct);
    }

    public async Task AddEvidenceAsync(Guid ticketId, Guid userId, string description, string? url, CancellationToken ct = default)
    {
        var ticket = await LoadAsync(ticketId, ct);
        _db.TicketEvidenceItems.Add(new TicketEvidence { TicketId = ticketId, UploadedByUserId = userId, Description = description, Url = url });
        AuditHelper.Log(_db, "Ticket", ticket.Id, "EVIDENCE_ADDED", userId, ticket.CorrelationId, description);
        await FinishAsync(ticket, ct);
    }

    public async Task CompleteAsync(Guid ticketId, Guid performedByUserId, CancellationToken ct = default)
    {
        var ticket = await LoadAsync(ticketId, ct);
        ticket.CompletionDate = DateTimeOffset.UtcNow;
        ticket.Status = TicketStatus.RESOLVED;
        AuditHelper.Log(_db, "Ticket", ticket.Id, "COMPLETED", performedByUserId, ticket.CorrelationId);
        await FinishAsync(ticket, ct);
    }

    public async Task CloseAsync(Guid ticketId, string? resolutionNotes, Guid performedByUserId, CancellationToken ct = default)
    {
        var ticket = await LoadAsync(ticketId, ct);
        ticket.Status = TicketStatus.CLOSED;
        ticket.ClosedAt = DateTimeOffset.UtcNow;
        ticket.ResolutionNotes = resolutionNotes;

        AuditHelper.Log(_db, "Ticket", ticket.Id, "CLOSED", performedByUserId, ticket.CorrelationId, resolutionNotes);
        await FinishAsync(ticket, ct);
    }

    private async Task<Ticket> LoadAsync(Guid ticketId, CancellationToken ct) =>
        await _db.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId, ct)
        ?? throw new InvalidOperationException($"Ticket {ticketId} no encontrado");

    private async Task FinishAsync(Ticket ticket, CancellationToken ct)
    {
        await _db.SaveChangesAsync(ct);
        await _notifier.NotifyTicketUpdatedAsync(ticket.Id, ct);
    }
}
