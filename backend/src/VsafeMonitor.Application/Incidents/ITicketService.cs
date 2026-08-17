namespace VsafeMonitor.Application.Incidents;

public interface ITicketService
{
    Task<Guid> CreateAsync(CreateTicketRequest request, CancellationToken ct = default);

    Task UpdateAsync(
        Guid ticketId,
        string? diagnosis,
        string? activities,
        Guid performedByUserId,
        CancellationToken ct = default);

    Task ScheduleAsync(Guid ticketId, DateTimeOffset scheduledDate, Guid performedByUserId, CancellationToken ct = default);
    Task RecordArrivalAsync(Guid ticketId, Guid performedByUserId, CancellationToken ct = default);
    Task AddPartAsync(Guid ticketId, string partName, int quantity, Guid performedByUserId, CancellationToken ct = default);
    Task AddEvidenceAsync(Guid ticketId, Guid userId, string description, string? url, CancellationToken ct = default);
    Task CompleteAsync(Guid ticketId, Guid performedByUserId, CancellationToken ct = default);
    Task CloseAsync(Guid ticketId, string? resolutionNotes, Guid performedByUserId, CancellationToken ct = default);
}
