using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Application.RealTime;
using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Audit;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Infrastructure.Rules;

/// <summary>
/// Ejecuta las acciones humanas sobre una alarma, validando cada transicion contra
/// AlarmStateMachine y dejando un AlarmStateTransition auditado por cada cambio.
/// </summary>
public class AlarmActionService : IAlarmActionService
{
    private readonly VsafeDbContext _db;
    private readonly IRealtimeNotifier _notifier;

    public AlarmActionService(VsafeDbContext db, IRealtimeNotifier notifier)
    {
        _db = db;
        _notifier = notifier;
    }

    public async Task AcknowledgeAsync(Guid alarmId, Guid userId, string? comment = null, CancellationToken ct = default)
    {
        var alarm = await LoadAsync(alarmId, ct);
        await TransitionAsync(alarm, AlarmStatus.ACKNOWLEDGED, userId, comment, null, null, ct);
        alarm.AcknowledgedByUserId = userId;
        alarm.AcknowledgedAt = DateTimeOffset.UtcNow;

        var incidentLink = await _db.IncidentAlarms
            .Include(ia => ia.Incident)
            .FirstOrDefaultAsync(ia => ia.AlarmId == alarmId, ct);
        if (incidentLink is not null)
        {
            if (incidentLink.Incident.AcknowledgedAt is null) incidentLink.Incident.AcknowledgedAt = alarm.AcknowledgedAt;
            if (incidentLink.Incident.Status == IncidentStatus.OPEN) incidentLink.Incident.Status = IncidentStatus.IN_PROGRESS;
        }

        await FinishAsync(alarm, ct);
        if (incidentLink is not null) await _notifier.NotifyIncidentUpdatedAsync(incidentLink.IncidentId, ct);
    }

    public async Task AssignAsync(Guid alarmId, Guid assigneeUserId, Guid performedByUserId, string? comment = null, CancellationToken ct = default)
    {
        var alarm = await LoadAsync(alarmId, ct);
        var target = alarm.Status is AlarmStatus.NEW or AlarmStatus.UNASSIGNED ? AlarmStatus.ASSIGNED : alarm.Status;
        if (target != alarm.Status)
        {
            await TransitionAsync(alarm, target, performedByUserId, comment, null, null, ct);
        }
        alarm.AssignedToUserId = assigneeUserId;
        AuditHelper.Log(_db, "Alarm", alarm.Id, "ASSIGNED", performedByUserId, alarm.CorrelationId, comment);
        await FinishAsync(alarm, ct);
    }

    public async Task ChangePriorityAsync(Guid alarmId, AlarmPriority priority, Guid performedByUserId, string? comment = null, CancellationToken ct = default)
    {
        var alarm = await LoadAsync(alarmId, ct);
        alarm.Priority = priority;
        AuditHelper.Log(_db, "Alarm", alarm.Id, "PRIORITY_CHANGED", performedByUserId, alarm.CorrelationId, comment ?? priority.ToString());
        await FinishAsync(alarm, ct);
    }

    public async Task StartDiagnosisAsync(Guid alarmId, Guid performedByUserId, string? comment = null, CancellationToken ct = default)
    {
        var alarm = await LoadAsync(alarmId, ct);
        await TransitionAsync(alarm, AlarmStatus.DIAGNOSING, performedByUserId, comment, null, null, ct);
        await FinishAsync(alarm, ct);
    }

    public async Task SilenceAsync(Guid alarmId, int minutes, Guid performedByUserId, string? reason = null, CancellationToken ct = default)
    {
        var alarm = await LoadAsync(alarmId, ct);
        await TransitionAsync(alarm, AlarmStatus.SUPPRESSED, performedByUserId, null, reason, null, ct);
        alarm.SilencedUntil = DateTimeOffset.UtcNow.AddMinutes(minutes);
        await FinishAsync(alarm, ct);
    }

    public async Task MarkFalsePositiveAsync(Guid alarmId, Guid performedByUserId, string? reason = null, CancellationToken ct = default)
    {
        var alarm = await LoadAsync(alarmId, ct);
        await TransitionAsync(alarm, AlarmStatus.FALSE_POSITIVE, performedByUserId, null, reason, null, ct);
        await FinishAsync(alarm, ct);
    }

    public async Task MarkDuplicateAsync(Guid alarmId, Guid duplicateOfAlarmId, Guid performedByUserId, string? reason = null, CancellationToken ct = default)
    {
        var alarm = await LoadAsync(alarmId, ct);
        await TransitionAsync(alarm, AlarmStatus.DUPLICATE, performedByUserId, null, reason, null, ct);
        alarm.DuplicateOfAlarmId = duplicateOfAlarmId;
        await FinishAsync(alarm, ct);
    }

    public async Task ResolveAsync(Guid alarmId, Guid performedByUserId, string? comment = null, CancellationToken ct = default)
    {
        var alarm = await LoadAsync(alarmId, ct);
        await TransitionAsync(alarm, AlarmStatus.RESOLVED, performedByUserId, comment, null, null, ct);
        alarm.ResolvedAt = DateTimeOffset.UtcNow;
        await FinishAsync(alarm, ct);
    }

    public async Task CloseAsync(Guid alarmId, Guid performedByUserId, string? comment = null, CancellationToken ct = default)
    {
        var alarm = await LoadAsync(alarmId, ct);
        await TransitionAsync(alarm, AlarmStatus.CLOSED, performedByUserId, comment, null, null, ct);
        alarm.ClosedAt = DateTimeOffset.UtcNow;
        await FinishAsync(alarm, ct);
    }

    public async Task ReopenAsync(Guid alarmId, Guid performedByUserId, string? reason = null, CancellationToken ct = default)
    {
        var alarm = await LoadAsync(alarmId, ct);
        await TransitionAsync(alarm, AlarmStatus.REOPENED, performedByUserId, null, reason, null, ct);
        alarm.ResolvedAt = null;
        alarm.ClosedAt = null;
        await FinishAsync(alarm, ct);
    }

    private async Task<Alarm> LoadAsync(Guid alarmId, CancellationToken ct) =>
        await _db.Alarms.FirstOrDefaultAsync(a => a.Id == alarmId, ct)
        ?? throw new InvalidOperationException($"Alarma {alarmId} no encontrada");

    /// <summary>Valida la transicion contra AlarmStateMachine, registra AlarmStateTransition y actualiza Alarm.Status.</summary>
    private Task TransitionAsync(Alarm alarm, AlarmStatus to, Guid? performedByUserId, string? comment, string? reason, string? evidenceUrl, CancellationToken ct)
    {
        if (!AlarmStateMachine.CanTransition(alarm.Status, to))
        {
            throw new InvalidOperationException($"Transicion invalida de {alarm.Status} a {to}");
        }

        _db.AlarmStateTransitions.Add(new AlarmStateTransition
        {
            AlarmId = alarm.Id,
            FromStatus = alarm.Status,
            ToStatus = to,
            PerformedByUserId = performedByUserId,
            Comment = comment,
            Reason = reason,
            EvidenceUrl = evidenceUrl
        });
        AuditHelper.Log(_db, "Alarm", alarm.Id, $"{alarm.Status}_TO_{to}", performedByUserId, alarm.CorrelationId, comment ?? reason);
        alarm.Status = to;
        return Task.CompletedTask;
    }

    private async Task FinishAsync(Alarm alarm, CancellationToken ct)
    {
        await _db.SaveChangesAsync(ct);
        await _notifier.NotifyAlarmUpdatedAsync(alarm.Id, ct);
    }
}
