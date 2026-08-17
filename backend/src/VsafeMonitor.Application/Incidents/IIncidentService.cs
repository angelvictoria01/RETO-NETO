using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Application.Incidents;

public interface IIncidentService
{
    Task AssignAsync(Guid incidentId, Guid assignedToUserId, Guid performedByUserId, string? comment = null, CancellationToken ct = default);

    Task UpdateDetailsAsync(
        Guid incidentId,
        string? diagnosis,
        string? rootCause,
        string? solution,
        string? supportGroup,
        AlarmPriority? priority,
        Guid performedByUserId,
        CancellationToken ct = default);

    Task AddCommentAsync(Guid incidentId, Guid userId, string comment, CancellationToken ct = default);
    Task AddEvidenceAsync(Guid incidentId, Guid userId, string description, string? url, CancellationToken ct = default);

    Task<Guid> StartSlaPauseAsync(Guid incidentId, SlaPauseReason reason, string? comment, Guid userId, CancellationToken ct = default);
    Task EndSlaPauseAsync(Guid incidentId, Guid pauseId, Guid userId, CancellationToken ct = default);

    Task ResolveAsync(Guid incidentId, Guid performedByUserId, CancellationToken ct = default);
    Task CloseAsync(Guid incidentId, string? resolutionNotes, Guid performedByUserId, CancellationToken ct = default);
    Task ReopenAsync(Guid incidentId, Guid performedByUserId, string? reason = null, CancellationToken ct = default);
}
