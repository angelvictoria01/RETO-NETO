using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Application.Common;
using VsafeMonitor.Application.Incidents;
using VsafeMonitor.Application.RealTime;
using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Audit;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Infrastructure.Incidents;

public class IncidentService : IIncidentService
{
    private readonly VsafeDbContext _db;
    private readonly IRealtimeNotifier _notifier;

    public IncidentService(VsafeDbContext db, IRealtimeNotifier notifier)
    {
        _db = db;
        _notifier = notifier;
    }

    public async Task AssignAsync(Guid incidentId, Guid assignedToUserId, Guid performedByUserId, string? comment = null, CancellationToken ct = default)
    {
        var incident = await LoadAsync(incidentId, ct);

        incident.AssignedToUserId = assignedToUserId;
        if (incident.Status == IncidentStatus.OPEN) incident.Status = IncidentStatus.IN_PROGRESS;
        incident.FirstResponseAt ??= DateTimeOffset.UtcNow;

        AuditHelper.Log(_db, "Incident", incident.Id, "ASSIGNED", performedByUserId, incident.CorrelationId, comment);
        await FinishAsync(incident, ct);
    }

    public async Task UpdateDetailsAsync(
        Guid incidentId, string? diagnosis, string? rootCause, string? solution, string? supportGroup,
        AlarmPriority? priority, Guid performedByUserId, CancellationToken ct = default)
    {
        var incident = await LoadAsync(incidentId, ct);

        if (diagnosis is not null) incident.Diagnosis = diagnosis;
        if (rootCause is not null) incident.RootCause = rootCause;
        if (solution is not null) incident.Solution = solution;
        if (supportGroup is not null) incident.SupportGroup = supportGroup;
        if (priority.HasValue) incident.Priority = priority.Value;
        incident.FirstResponseAt ??= DateTimeOffset.UtcNow;

        AuditHelper.Log(_db, "Incident", incident.Id, "UPDATED", performedByUserId, incident.CorrelationId, diagnosis);
        await FinishAsync(incident, ct);
    }

    public async Task AddCommentAsync(Guid incidentId, Guid userId, string comment, CancellationToken ct = default)
    {
        var incident = await LoadAsync(incidentId, ct);
        _db.IncidentComments.Add(new IncidentComment { IncidentId = incidentId, UserId = userId, Comment = comment });
        incident.FirstResponseAt ??= DateTimeOffset.UtcNow;
        AuditHelper.Log(_db, "Incident", incident.Id, "COMMENT_ADDED", userId, incident.CorrelationId, comment);
        await FinishAsync(incident, ct);
    }

    public async Task AddEvidenceAsync(Guid incidentId, Guid userId, string description, string? url, CancellationToken ct = default)
    {
        var incident = await LoadAsync(incidentId, ct);
        _db.IncidentEvidenceItems.Add(new IncidentEvidence { IncidentId = incidentId, UploadedByUserId = userId, Description = description, Url = url });
        AuditHelper.Log(_db, "Incident", incident.Id, "EVIDENCE_ADDED", userId, incident.CorrelationId, description);
        await FinishAsync(incident, ct);
    }

    public async Task<Guid> StartSlaPauseAsync(Guid incidentId, SlaPauseReason reason, string? comment, Guid userId, CancellationToken ct = default)
    {
        var incident = await LoadAsync(incidentId, ct);

        var alreadyPaused = await _db.SlaPauses.AnyAsync(p => p.IncidentId == incidentId && p.EndedAt == null, ct);
        if (alreadyPaused) throw new InvalidOperationException("El SLA de este incidente ya esta pausado");

        var pause = new SlaPause { IncidentId = incidentId, Reason = reason, Comment = comment, StartedByUserId = userId };
        _db.SlaPauses.Add(pause);
        AuditHelper.Log(_db, "Incident", incident.Id, "SLA_PAUSED", userId, incident.CorrelationId, $"{reason}: {comment}");
        await FinishAsync(incident, ct);
        return pause.Id;
    }

    public async Task EndSlaPauseAsync(Guid incidentId, Guid pauseId, Guid userId, CancellationToken ct = default)
    {
        var incident = await LoadAsync(incidentId, ct);
        var pause = await _db.SlaPauses.FirstOrDefaultAsync(p => p.Id == pauseId && p.IncidentId == incidentId, ct)
            ?? throw new InvalidOperationException($"Pausa {pauseId} no encontrada");
        if (pause.EndedAt is not null) throw new InvalidOperationException("La pausa ya fue cerrada");

        pause.EndedAt = DateTimeOffset.UtcNow;
        pause.EndedByUserId = userId;
        var minutes = (pause.EndedAt.Value - pause.StartedAt).TotalMinutes;
        incident.PausedMinutesTotal += minutes;
        incident.SlaDueAt = incident.SlaDueAt.AddMinutes(minutes);

        AuditHelper.Log(_db, "Incident", incident.Id, "SLA_RESUMED", userId, incident.CorrelationId, $"{minutes:F0} min pausados");
        await FinishAsync(incident, ct);
    }

    public async Task ResolveAsync(Guid incidentId, Guid performedByUserId, CancellationToken ct = default)
    {
        var incident = await LoadAsync(incidentId, ct);

        var now = DateTimeOffset.UtcNow;
        incident.Status = IncidentStatus.RESOLVED;
        incident.ResolvedAt = now;
        incident.ResolutionMinutes = (now - incident.OpenedAt).TotalMinutes - incident.PausedMinutesTotal;
        incident.SlaBreached = SlaCalculator.IsBreached(incident.SlaDueAt, now, now);

        AuditHelper.Log(_db, "Incident", incident.Id, "RESOLVED", performedByUserId, incident.CorrelationId);
        await FinishAsync(incident, ct);
    }

    public async Task CloseAsync(Guid incidentId, string? resolutionNotes, Guid performedByUserId, CancellationToken ct = default)
    {
        var incident = await LoadAsync(incidentId, ct);

        var now = DateTimeOffset.UtcNow;
        incident.Status = IncidentStatus.CLOSED;
        incident.ClosedAt = now;
        if (incident.ResolvedAt is null)
        {
            incident.ResolvedAt = now;
            incident.ResolutionMinutes = (now - incident.OpenedAt).TotalMinutes - incident.PausedMinutesTotal;
        }
        incident.SlaBreached = SlaCalculator.IsBreached(incident.SlaDueAt, incident.ResolvedAt, now);
        if (resolutionNotes is not null) incident.Solution ??= resolutionNotes;

        AuditHelper.Log(_db, "Incident", incident.Id, "CLOSED", performedByUserId, incident.CorrelationId, resolutionNotes);
        await FinishAsync(incident, ct);
    }

    public async Task ReopenAsync(Guid incidentId, Guid performedByUserId, string? reason = null, CancellationToken ct = default)
    {
        var incident = await LoadAsync(incidentId, ct);

        incident.Status = IncidentStatus.IN_PROGRESS;
        incident.ResolvedAt = null;
        incident.ClosedAt = null;

        AuditHelper.Log(_db, "Incident", incident.Id, "REOPENED", performedByUserId, incident.CorrelationId, reason);
        await FinishAsync(incident, ct);
    }

    private async Task<Incident> LoadAsync(Guid incidentId, CancellationToken ct) =>
        await _db.Incidents.FirstOrDefaultAsync(i => i.Id == incidentId, ct)
        ?? throw new InvalidOperationException($"Incidente {incidentId} no encontrado");

    private async Task FinishAsync(Incident incident, CancellationToken ct)
    {
        await _db.SaveChangesAsync(ct);
        await _notifier.NotifyIncidentUpdatedAsync(incident.Id, ct);
    }
}
