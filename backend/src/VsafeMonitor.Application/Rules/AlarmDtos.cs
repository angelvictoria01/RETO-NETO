namespace VsafeMonitor.Application.Rules;

public record AlarmDto(
    Guid Id,
    Guid DeviceId,
    string DeviceName,
    string DeviceSerialNumber,
    string ClientName,
    string BranchName,
    string? ComponentName,
    string Code,
    string Severity,
    string Priority,
    string Status,
    string Message,
    DateTimeOffset RaisedAt,
    string? AssignedToUserName,
    string? AcknowledgedByUserName,
    DateTimeOffset? AcknowledgedAt,
    DateTimeOffset? ResolvedAt,
    DateTimeOffset? ClosedAt,
    DateTimeOffset? SilencedUntil,
    DateTimeOffset SlaDueAt,
    Guid CorrelationId);

public record AlarmTransitionDto(
    DateTimeOffset PerformedAt,
    string FromStatus,
    string ToStatus,
    string? PerformedByUserName,
    string? Comment,
    string? Reason,
    string? EvidenceUrl);

public record AcknowledgeAlarmRequest(Guid UserId, string? Comment);
public record AssignAlarmRequest(Guid AssigneeUserId, string? Comment);
public record ChangePriorityRequest(string Priority, string? Comment);
public record SilenceAlarmRequest(int Minutes, string? Reason);
public record ReasonRequest(string? Reason);
public record CommentRequest(string? Comment);
public record MarkDuplicateRequest(Guid DuplicateOfAlarmId, string? Reason);

public record AlarmRuleDto(
    Guid Id,
    string Code,
    string Name,
    string TriggerEventType,
    string? ConditionDescription,
    double? ThresholdValue,
    int? DurationMinutes,
    int? RepetitionCount,
    int? RepetitionWindowMinutes,
    int? HeartbeatAbsenceMinutes,
    int? CooldownMinutes,
    int? AutoCloseAfterMinutes,
    bool SuppressDuringMaintenance,
    string ResultingSeverity,
    string DefaultPriority,
    int SlaTargetMinutes,
    bool IsActive,
    bool AutoCreateIncident);
