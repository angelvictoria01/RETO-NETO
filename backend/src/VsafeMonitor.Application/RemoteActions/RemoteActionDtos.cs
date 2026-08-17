namespace VsafeMonitor.Application.RemoteActions;

public record RemoteActionDto(
    Guid Id,
    Guid DeviceId,
    string DeviceName,
    Guid? IncidentId,
    string ActionType,
    string Status,
    string RequestedByUserName,
    DateTimeOffset RequestedAt,
    DateTimeOffset? SentAt,
    DateTimeOffset? AckedAt,
    DateTimeOffset? CompletedAt,
    string? ResultMessage);

public record ExecuteRemoteActionRequest(
    Guid DeviceId,
    string ActionType,
    Guid RequestedByUserId,
    Guid? IncidentId);
