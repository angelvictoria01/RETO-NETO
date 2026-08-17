using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Application.Rules;

/// <summary>Acciones humanas sobre una alarma ya generada. Cada una registra una AlarmStateTransition auditada.</summary>
public interface IAlarmActionService
{
    Task AcknowledgeAsync(Guid alarmId, Guid userId, string? comment = null, CancellationToken ct = default);
    Task AssignAsync(Guid alarmId, Guid assigneeUserId, Guid performedByUserId, string? comment = null, CancellationToken ct = default);
    Task ChangePriorityAsync(Guid alarmId, AlarmPriority priority, Guid performedByUserId, string? comment = null, CancellationToken ct = default);
    Task StartDiagnosisAsync(Guid alarmId, Guid performedByUserId, string? comment = null, CancellationToken ct = default);
    Task SilenceAsync(Guid alarmId, int minutes, Guid performedByUserId, string? reason = null, CancellationToken ct = default);
    Task MarkFalsePositiveAsync(Guid alarmId, Guid performedByUserId, string? reason = null, CancellationToken ct = default);
    Task MarkDuplicateAsync(Guid alarmId, Guid duplicateOfAlarmId, Guid performedByUserId, string? reason = null, CancellationToken ct = default);
    Task ResolveAsync(Guid alarmId, Guid performedByUserId, string? comment = null, CancellationToken ct = default);
    Task CloseAsync(Guid alarmId, Guid performedByUserId, string? comment = null, CancellationToken ct = default);
    Task ReopenAsync(Guid alarmId, Guid performedByUserId, string? reason = null, CancellationToken ct = default);
}
