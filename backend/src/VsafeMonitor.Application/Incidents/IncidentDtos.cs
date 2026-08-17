namespace VsafeMonitor.Application.Incidents;

public record IncidentCommentDto(Guid Id, string UserName, string Comment, DateTimeOffset CreatedAt);

public record IncidentEvidenceDto(Guid Id, string UserName, string Description, string? Url, DateTimeOffset CreatedAt);

public record SlaPauseDto(
    Guid Id,
    string Reason,
    string? Comment,
    string StartedByUserName,
    DateTimeOffset StartedAt,
    string? EndedByUserName,
    DateTimeOffset? EndedAt);

public record IncidentDto(
    Guid Id,
    string FolioNumber,
    string Title,
    string? Description,
    Guid SourceAlarmId,
    Guid DeviceId,
    string DeviceName,
    string ClientName,
    string BranchName,
    string Severity,
    string Priority,
    string Status,
    string? AssignedToUserName,
    string? SupportGroup,
    string? Diagnosis,
    string? RootCause,
    string? Solution,
    DateTimeOffset OpenedAt,
    DateTimeOffset? AcknowledgedAt,
    DateTimeOffset? FirstResponseAt,
    DateTimeOffset? ResolvedAt,
    DateTimeOffset? ClosedAt,
    int SlaTargetMinutes,
    DateTimeOffset SlaDueAt,
    bool SlaBreached,
    double? ResolutionMinutes,
    double PausedMinutesTotal,
    Guid CorrelationId,
    List<Guid> AlarmIds,
    List<IncidentCommentDto> Comments,
    List<IncidentEvidenceDto> Evidence,
    List<SlaPauseDto> SlaPauses);

public record AssignIncidentRequest(Guid AssignedToUserId, string? Comment);

public record CloseIncidentRequest(string? ResolutionNotes);

public record ReopenIncidentRequest(string? Reason);

public record UpdateIncidentDetailsRequest(
    string? Diagnosis,
    string? RootCause,
    string? Solution,
    string? SupportGroup,
    string? Priority);

public record AddCommentRequest(Guid UserId, string Comment);

public record AddEvidenceRequest(Guid UserId, string Description, string? Url);

public record StartSlaPauseRequest(string Reason, string? Comment, Guid UserId);

public record TicketPartDto(Guid Id, string PartName, int Quantity);

public record TicketEvidenceDto(Guid Id, string UserName, string Description, string? Url, DateTimeOffset CreatedAt);

public record TicketDto(
    Guid Id,
    string TicketNumber,
    Guid IncidentId,
    string Subject,
    string Status,
    string Priority,
    string ServiceType,
    string? AssignedToUserName,
    string CreatedByUserName,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ScheduledDate,
    DateTimeOffset? ArrivalDate,
    DateTimeOffset? CompletionDate,
    DateTimeOffset? ClosedAt,
    string? Diagnosis,
    string? Activities,
    string? ResolutionNotes,
    List<TicketPartDto> Parts,
    List<TicketEvidenceDto> Evidence);

public record CreateTicketRequest(
    Guid IncidentId,
    string Subject,
    string Priority,
    string ServiceType,
    Guid CreatedByUserId,
    Guid? AssignedToUserId);

public record UpdateTicketRequest(string? Diagnosis, string? Activities);

public record ScheduleTicketRequest(DateTimeOffset ScheduledDate);

public record AddTicketPartRequest(string PartName, int Quantity);

public record TimelineEntryDto(
    DateTimeOffset Timestamp,
    string EntityType,
    Guid EntityId,
    string Action,
    string? PerformedByUserName,
    string? DetailsJson);
