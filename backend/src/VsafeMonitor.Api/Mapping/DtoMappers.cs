using VsafeMonitor.Application.Devices;
using VsafeMonitor.Application.Incidents;
using VsafeMonitor.Application.RemoteActions;
using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Entities;

namespace VsafeMonitor.Api.Mapping;

public static class DtoMappers
{
    public static DeviceListItemDto ToListItemDto(Device d, int activeAlarmCount) => new(
        d.Id, d.SerialNumber, d.Name, d.Client.Name, d.Branch.Name, d.DeviceModel.Name,
        d.DeviceModel.Category.ToString(), d.Status.ToString(), d.IsOnline, d.HealthScore,
        d.LastHeartbeatAt, d.LastCpuPercent, d.LastMemoryPercent, d.LastDiskPercent, activeAlarmCount);

    public static ComponentDto ToComponentDto(Component c) => new(
        c.Id, c.Type.ToString(), c.Name, c.Status.ToString(), c.LastValue, c.LastUpdatedAt);

    public static TelemetryPointDto ToTelemetryPointDto(TelemetrySnapshot t) => new(
        t.Timestamp, t.CpuPercent, t.MemoryPercent, t.DiskPercent);

    public static DeviceDetailDto ToDetailDto(Device d, List<ComponentDto> components, List<TelemetryPointDto> telemetry) => new(
        d.Id, d.SerialNumber, d.Name, d.ClientId, d.Client.Name, d.BranchId, d.Branch.Name,
        d.Branch.City, d.Branch.State, d.DeviceModelId, d.DeviceModel.Name, d.DeviceModel.Category.ToString(),
        d.Status.ToString(), d.IsOnline, d.HealthScore, d.FirmwareVersion, d.SimulatedIpAddress, d.InstalledAt,
        d.LastHeartbeatAt, d.LastTelemetryAt, d.LastCpuPercent, d.LastMemoryPercent, d.LastDiskPercent,
        components, telemetry);

    public static AlarmDto ToAlarmDto(Alarm a) => new(
        a.Id, a.DeviceId, a.Device.Name, a.Device.SerialNumber, a.Device.Client.Name, a.Device.Branch.Name,
        a.Component?.Name, a.Code, a.Severity.ToString(), a.Priority.ToString(), a.Status.ToString(), a.Message,
        a.RaisedAt, a.AssignedToUser?.FullName, a.AcknowledgedByUser?.FullName, a.AcknowledgedAt,
        a.ResolvedAt, a.ClosedAt, a.SilencedUntil, a.SlaDueAt, a.CorrelationId);

    public static AlarmTransitionDto ToTransitionDto(AlarmStateTransition t) => new(
        t.PerformedAt, t.FromStatus.ToString(), t.ToStatus.ToString(), t.PerformedByUser?.FullName, t.Comment, t.Reason, t.EvidenceUrl);

    public static IncidentCommentDto ToCommentDto(IncidentComment c) => new(c.Id, c.User.FullName, c.Comment, c.CreatedAt);

    public static IncidentEvidenceDto ToEvidenceDto(IncidentEvidence e) => new(e.Id, e.UploadedByUser.FullName, e.Description, e.Url, e.CreatedAt);

    public static SlaPauseDto ToSlaPauseDto(SlaPause p) => new(
        p.Id, p.Reason.ToString(), p.Comment, p.StartedByUser.FullName, p.StartedAt, p.EndedByUser?.FullName, p.EndedAt);

    public static IncidentDto ToIncidentDto(Incident i) => new(
        i.Id, i.FolioNumber, i.Title, i.Description, i.SourceAlarmId, i.DeviceId, i.Device.Name, i.Client.Name, i.Branch.Name,
        i.Severity.ToString(), i.Priority.ToString(), i.Status.ToString(), i.AssignedToUser?.FullName, i.SupportGroup,
        i.Diagnosis, i.RootCause, i.Solution, i.OpenedAt, i.AcknowledgedAt, i.FirstResponseAt, i.ResolvedAt, i.ClosedAt,
        i.SlaTargetMinutes, i.SlaDueAt, i.SlaBreached, i.ResolutionMinutes, i.PausedMinutesTotal, i.CorrelationId,
        i.IncidentAlarms.Select(ia => ia.AlarmId).ToList(),
        i.Comments.OrderBy(c => c.CreatedAt).Select(ToCommentDto).ToList(),
        i.EvidenceItems.OrderBy(e => e.CreatedAt).Select(ToEvidenceDto).ToList(),
        i.SlaPauses.OrderBy(p => p.StartedAt).Select(ToSlaPauseDto).ToList());

    public static TicketPartDto ToPartDto(TicketPart p) => new(p.Id, p.PartName, p.Quantity);

    public static TicketEvidenceDto ToTicketEvidenceDto(TicketEvidence e) => new(e.Id, e.UploadedByUser.FullName, e.Description, e.Url, e.CreatedAt);

    public static TicketDto ToTicketDto(Ticket t) => new(
        t.Id, t.TicketNumber, t.IncidentId, t.Subject, t.Status.ToString(), t.Priority.ToString(), t.ServiceType.ToString(),
        t.AssignedToUser?.FullName, t.CreatedByUser.FullName, t.CreatedAt, t.ScheduledDate, t.ArrivalDate, t.CompletionDate,
        t.ClosedAt, t.Diagnosis, t.Activities, t.ResolutionNotes,
        t.Parts.Select(ToPartDto).ToList(), t.EvidenceItems.Select(ToTicketEvidenceDto).ToList());

    public static RemoteActionDto ToRemoteActionDto(RemoteAction r) => new(
        r.Id, r.DeviceId, r.Device.Name, r.IncidentId, r.ActionType.ToString(), r.Status.ToString(),
        r.RequestedByUser.FullName, r.RequestedAt, r.SentAt, r.AckedAt, r.CompletedAt, r.ResultMessage);

    public static AlarmRuleDto ToAlarmRuleDto(AlarmRule r) => new(
        r.Id, r.Code, r.Name, r.TriggerEventType.ToString(), r.ConditionDescription, r.ThresholdValue,
        r.DurationMinutes, r.RepetitionCount, r.RepetitionWindowMinutes, r.HeartbeatAbsenceMinutes,
        r.CooldownMinutes, r.AutoCloseAfterMinutes, r.SuppressDuringMaintenance, r.ResultingSeverity.ToString(),
        r.DefaultPriority.ToString(), r.SlaTargetMinutes, r.IsActive, r.AutoCreateIncident);
}
