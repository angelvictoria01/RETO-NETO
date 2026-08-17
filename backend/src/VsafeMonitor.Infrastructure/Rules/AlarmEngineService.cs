using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VsafeMonitor.Application.Common;
using VsafeMonitor.Application.RealTime;
using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Audit;
using VsafeMonitor.Infrastructure.Common;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Infrastructure.Rules;

public class AlarmEngineService : IAlarmEngine
{
    private readonly VsafeDbContext _db;
    private readonly IRealtimeNotifier _notifier;
    private readonly IRuleConditionEvaluator _evaluator;
    private readonly ILogger<AlarmEngineService> _logger;

    private static readonly HashSet<AlarmStatus> TerminalStatuses = new()
    {
        AlarmStatus.RESOLVED, AlarmStatus.CLOSED, AlarmStatus.FALSE_POSITIVE, AlarmStatus.DUPLICATE
    };

    public AlarmEngineService(VsafeDbContext db, IRealtimeNotifier notifier, IRuleConditionEvaluator evaluator, ILogger<AlarmEngineService> logger)
    {
        _db = db;
        _notifier = notifier;
        _evaluator = evaluator;
        _logger = logger;
    }

    public async Task ProcessDeviceEventAsync(
        Guid deviceId, EventType eventType, Severity severity, string message, string? rawPayloadJson,
        DateTimeOffset occurredAt, EventType? relatedEventType = null, CancellationToken ct = default)
    {
        var device = await _db.Devices
            .Include(d => d.Client).Include(d => d.Branch).Include(d => d.DeviceModel).Include(d => d.Components)
            .FirstOrDefaultAsync(d => d.Id == deviceId, ct);
        if (device is null)
        {
            _logger.LogWarning("ProcessDeviceEventAsync: device {DeviceId} not found", deviceId);
            return;
        }

        var deviceEvent = new DeviceEvent
        {
            DeviceId = deviceId,
            EventType = eventType,
            Severity = severity,
            Message = message,
            RawPayloadJson = rawPayloadJson,
            OccurredAt = occurredAt
        };
        _db.DeviceEvents.Add(deviceEvent);
        AuditHelper.Log(_db, nameof(DeviceEvent), deviceEvent.Id, "CREATED", null, deviceEvent.CorrelationId, message);

        var affectedAlarmIds = new List<Guid>();
        Guid? affectedIncidentId = null;

        if (eventType == EventType.RECOVERY)
        {
            affectedIncidentId = await ResolveActiveAlarmsAsync(device, relatedEventType, occurredAt, deviceEvent.CorrelationId, ct);
        }
        else if (eventType is not (EventType.HEARTBEAT or EventType.TELEMETRY))
        {
            var rules = await _db.AlarmRules
                .Where(r => r.IsActive && r.TriggerEventType == eventType)
                .ToListAsync(ct);

            foreach (var rule in rules)
            {
                if (!RuleScopeMatcher.Matches(rule, device.ClientId, device.BranchId, device.DeviceModelId, device.Id, EventComponentMapper.InferComponentType(eventType)))
                    continue;

                var alarmId = await EvaluateAndRaiseAsync(device, rule, deviceEvent, occurredAt, ct);
                if (alarmId.HasValue)
                {
                    affectedAlarmIds.Add(alarmId.Value);
                    var incident = await _db.IncidentAlarms.FirstOrDefaultAsync(ia => ia.AlarmId == alarmId, ct);
                    if (incident is not null) affectedIncidentId = incident.IncidentId;
                }
            }

            device.Status = MapEventToDeviceStatus(eventType, severity, device.Status);
        }

        device.HealthScore = await ComputeHealthScoreAsync(device, ct);
        device.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(ct);

        await _notifier.NotifyDeviceUpdatedAsync(device.Id, ct);
        foreach (var alarmId in affectedAlarmIds) await _notifier.NotifyAlarmRaisedAsync(alarmId, ct);
        if (affectedIncidentId.HasValue) await _notifier.NotifyIncidentUpdatedAsync(affectedIncidentId.Value, ct);
    }

    public async Task EvaluateTelemetryThresholdsAsync(
        Guid deviceId, DateTimeOffset timestamp, double cpuPercent, double memoryPercent, double diskPercent, CancellationToken ct = default)
    {
        var device = await _db.Devices.FirstOrDefaultAsync(d => d.Id == deviceId, ct);
        if (device is null) return;

        var rules = await _db.AlarmRules
            .Where(r => r.IsActive && (r.TriggerEventType == EventType.HIGH_CPU || r.TriggerEventType == EventType.HIGH_MEMORY || r.TriggerEventType == EventType.DISK_ALMOST_FULL))
            .ToListAsync(ct);

        var context = new Dictionary<string, string>
        {
            ["cpuPercent"] = cpuPercent.ToString(CultureInfo.InvariantCulture),
            ["memoryPercent"] = memoryPercent.ToString(CultureInfo.InvariantCulture),
            ["diskPercent"] = diskPercent.ToString(CultureInfo.InvariantCulture)
        };

        foreach (var rule in rules)
        {
            if (!RuleScopeMatcher.Matches(rule, device.ClientId, device.BranchId, device.DeviceModelId, device.Id, null)) continue;

            var conditionTrue = EvaluateThresholdCondition(rule, context, cpuPercent, memoryPercent, diskPercent);
            var runtimeState = await GetOrCreateRuntimeStateAsync(rule.Id, device.Id, ct);

            if (conditionTrue)
            {
                if (runtimeState.ConditionActiveSince is null)
                {
                    runtimeState.ConditionActiveSince = timestamp;
                    await _db.SaveChangesAsync(ct);
                    continue;
                }

                var message = FriendlyMessage(rule.TriggerEventType, rule);
                await ProcessDeviceEventAsync(device.Id, rule.TriggerEventType, rule.ResultingSeverity, message, null, timestamp, ct: ct);
            }
            else if (runtimeState.ConditionActiveSince is not null)
            {
                runtimeState.ConditionActiveSince = null;
                await _db.SaveChangesAsync(ct);
                await ProcessDeviceEventAsync(device.Id, EventType.RECOVERY, Severity.NORMAL,
                    "Condicion de telemetria normalizada", null, timestamp, relatedEventType: rule.TriggerEventType, ct: ct);
            }
        }
    }

    /// <summary>Evalua repeticion/ventana, duracion sostenida y cooldown; si procede, crea la Alarm (y su Incident si aplica).</summary>
    private async Task<Guid?> EvaluateAndRaiseAsync(Device device, AlarmRule rule, DeviceEvent deviceEvent, DateTimeOffset occurredAt, CancellationToken ct)
    {
        var recentEvents = await GetRecentEventsAsync(device.Id, occurredAt, Math.Max(rule.RepetitionWindowMinutes ?? 15, 15), ct);

        if (rule.ConditionsJson is not null)
        {
            var condition = RuleConditionSerializer.Deserialize(rule.ConditionsJson);
            if (condition is not null)
            {
                var context = BuildEventContext(device, deviceEvent, occurredAt);
                if (!_evaluator.Evaluate(condition, context, recentEvents)) return null;
            }
        }

        var runtimeState = await GetOrCreateRuntimeStateAsync(rule.Id, device.Id, ct);

        if (rule.DurationMinutes.HasValue)
        {
            if (runtimeState.ConditionActiveSince is null)
            {
                runtimeState.ConditionActiveSince = occurredAt;
                await _db.SaveChangesAsync(ct);
                return null;
            }
            if ((occurredAt - runtimeState.ConditionActiveSince.Value).TotalMinutes < rule.DurationMinutes.Value)
            {
                return null;
            }
        }

        if (rule.RepetitionCount.HasValue)
        {
            var occurrences = LoadOccurrences(runtimeState).Where(t => (occurredAt - t).TotalMinutes <= (rule.RepetitionWindowMinutes ?? 1440)).ToList();
            occurrences.Add(occurredAt);
            runtimeState.OccurrenceTimestampsJson = JsonSerializer.Serialize(occurrences);

            if (occurrences.Count < rule.RepetitionCount.Value)
            {
                await _db.SaveChangesAsync(ct);
                return null;
            }
        }

        if (rule.CooldownMinutes.HasValue && runtimeState.LastFiredAt.HasValue &&
            (occurredAt - runtimeState.LastFiredAt.Value).TotalMinutes < rule.CooldownMinutes.Value)
        {
            await _db.SaveChangesAsync(ct);
            return null;
        }

        var suppressed = rule.SuppressDuringMaintenance && device.Status == DeviceStatus.MAINTENANCE;
        var componentType = EventComponentMapper.InferComponentType(rule.TriggerEventType);
        var component = componentType.HasValue ? device.Components.FirstOrDefault(c => c.Type == componentType.Value) : null;

        var alarm = new Alarm
        {
            DeviceId = device.Id,
            AlarmRuleId = rule.Id,
            DeviceEventId = deviceEvent.Id,
            ComponentId = component?.Id,
            Code = rule.Code,
            Severity = rule.ResultingSeverity,
            Priority = rule.DefaultPriority,
            Status = suppressed ? AlarmStatus.MAINTENANCE : AlarmStatus.NEW,
            Message = deviceEvent.Message,
            RaisedAt = occurredAt,
            SlaDueAt = SlaCalculator.DueAt(occurredAt, rule.SlaTargetMinutes),
            CorrelationId = deviceEvent.CorrelationId
        };
        _db.Alarms.Add(alarm);
        AuditHelper.Log(_db, nameof(Alarm), alarm.Id, "RAISED", null, alarm.CorrelationId, deviceEvent.Message);
        _db.AlarmStateTransitions.Add(new AlarmStateTransition
        {
            AlarmId = alarm.Id,
            FromStatus = alarm.Status,
            ToStatus = alarm.Status,
            PerformedByUserId = null,
            Comment = suppressed ? "Alarma generada durante mantenimiento (silenciada)" : "Alarma generada por el motor de reglas"
        });

        runtimeState.LastFiredAt = occurredAt;
        runtimeState.OccurrenceTimestampsJson = null;

        if (!suppressed)
        {
            var recipients = await _db.Users
                .Where(u => u.IsActive && (u.Role == UserRole.MONITORISTA || u.Role == UserRole.SUPERVISOR))
                .ToListAsync(ct);
            foreach (var recipient in recipients)
            {
                _db.Alerts.Add(new Alert
                {
                    AlarmId = alarm.Id,
                    RecipientUserId = recipient.Id,
                    Channel = AlertChannel.IN_APP,
                    SentAt = occurredAt,
                    CorrelationId = alarm.CorrelationId
                });
            }

            if (rule.AutoCreateIncident)
            {
                var incident = new Incident
                {
                    FolioNumber = FolioGenerator.Generate("INC", occurredAt),
                    Title = $"{FriendlyEventName(rule.TriggerEventType)} - {device.Name}",
                    Description = deviceEvent.Message,
                    SourceAlarmId = alarm.Id,
                    DeviceId = device.Id,
                    ClientId = device.ClientId,
                    BranchId = device.BranchId,
                    Severity = rule.ResultingSeverity,
                    Priority = rule.DefaultPriority,
                    Status = IncidentStatus.OPEN,
                    OpenedAt = occurredAt,
                    SlaTargetMinutes = rule.SlaTargetMinutes,
                    SlaDueAt = alarm.SlaDueAt,
                    CorrelationId = alarm.CorrelationId
                };
                _db.Incidents.Add(incident);
                _db.IncidentAlarms.Add(new IncidentAlarm { Incident = incident, Alarm = alarm });
                AuditHelper.Log(_db, nameof(Incident), incident.Id, "OPENED", null, incident.CorrelationId, deviceEvent.Message);
            }
        }

        await _db.SaveChangesAsync(ct);
        return alarm.Id;
    }

    private async Task<Guid?> ResolveActiveAlarmsAsync(Device device, EventType? relatedEventType, DateTimeOffset occurredAt, Guid correlationId, CancellationToken ct)
    {
        var query = _db.Alarms
            .Include(a => a.AlarmRule)
            .Where(a => a.DeviceId == device.Id && !TerminalStatuses.Contains(a.Status));

        if (relatedEventType.HasValue)
        {
            query = query.Where(a => a.AlarmRule.TriggerEventType == relatedEventType.Value);
        }

        var activeAlarms = await query.ToListAsync(ct);
        Guid? incidentId = null;

        foreach (var alarm in activeAlarms)
        {
            if (!AlarmStateMachine.CanTransition(alarm.Status, AlarmStatus.RESOLVED)) continue;

            _db.AlarmStateTransitions.Add(new AlarmStateTransition
            {
                AlarmId = alarm.Id,
                FromStatus = alarm.Status,
                ToStatus = AlarmStatus.RESOLVED,
                PerformedByUserId = null,
                Comment = "Condicion normalizada"
            });
            alarm.Status = AlarmStatus.RESOLVED;
            alarm.ResolvedAt = occurredAt;
            AuditHelper.Log(_db, nameof(Alarm), alarm.Id, "RESOLVED", null, correlationId, "Condicion normalizada");

            var runtimeState = await _db.RuleRuntimeStates.FirstOrDefaultAsync(s => s.AlarmRuleId == alarm.AlarmRuleId && s.DeviceId == device.Id, ct);
            if (runtimeState is not null) runtimeState.ConditionActiveSince = null;

            var link = await _db.IncidentAlarms
                .Include(ia => ia.Incident)
                .FirstOrDefaultAsync(ia => ia.AlarmId == alarm.Id, ct);
            if (link is not null && link.Incident.Status is IncidentStatus.OPEN or IncidentStatus.IN_PROGRESS)
            {
                link.Incident.Status = IncidentStatus.RESOLVED;
                link.Incident.ResolvedAt = occurredAt;
                link.Incident.ResolutionMinutes = (occurredAt - link.Incident.OpenedAt).TotalMinutes - link.Incident.PausedMinutesTotal;
                link.Incident.SlaBreached = SlaCalculator.IsBreached(link.Incident.SlaDueAt, occurredAt, occurredAt);
                AuditHelper.Log(_db, nameof(Incident), link.Incident.Id, "RESOLVED", null, correlationId, "Alarma asociada resuelta");
                incidentId = link.Incident.Id;
            }
        }

        if (device.Status is not (DeviceStatus.MAINTENANCE or DeviceStatus.SECURITY_LOCK or DeviceStatus.WAITING_FOR_PART or DeviceStatus.RETIRED))
        {
            device.Status = device.IsOnline ? DeviceStatus.ONLINE : DeviceStatus.OFFLINE;
        }

        return incidentId;
    }

    private async Task<List<RecentEventInfo>> GetRecentEventsAsync(Guid deviceId, DateTimeOffset now, int windowMinutes, CancellationToken ct)
    {
        var since = now.AddMinutes(-windowMinutes);
        return await _db.DeviceEvents
            .Where(e => e.DeviceId == deviceId && e.OccurredAt >= since && e.OccurredAt <= now)
            .OrderByDescending(e => e.OccurredAt)
            .Select(e => new RecentEventInfo(e.EventType, e.OccurredAt))
            .ToListAsync(ct);
    }

    private Dictionary<string, string> BuildEventContext(Device device, DeviceEvent deviceEvent, DateTimeOffset occurredAt)
    {
        var afterHours = IsAfterHours(device, occurredAt);
        return new Dictionary<string, string>
        {
            ["eventType"] = deviceEvent.EventType.ToString(),
            ["severity"] = deviceEvent.Severity.ToString(),
            ["cpuPercent"] = (device.LastCpuPercent ?? 0).ToString(CultureInfo.InvariantCulture),
            ["memoryPercent"] = (device.LastMemoryPercent ?? 0).ToString(CultureInfo.InvariantCulture),
            ["diskPercent"] = (device.LastDiskPercent ?? 0).ToString(CultureInfo.InvariantCulture),
            ["afterHours"] = afterHours ? "1" : "0"
        };
    }

    private static bool IsAfterHours(Device device, DateTimeOffset occurredAt)
    {
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(device.Branch.TimeZone);
            var local = TimeZoneInfo.ConvertTime(occurredAt, tz);
            return local.Hour < device.Branch.OperatingHourStart || local.Hour >= device.Branch.OperatingHourEnd;
        }
        catch (TimeZoneNotFoundException)
        {
            var hour = occurredAt.Hour;
            return hour < device.Branch.OperatingHourStart || hour >= device.Branch.OperatingHourEnd;
        }
    }

    private static List<DateTimeOffset> LoadOccurrences(RuleRuntimeState state) =>
        string.IsNullOrWhiteSpace(state.OccurrenceTimestampsJson)
            ? new List<DateTimeOffset>()
            : JsonSerializer.Deserialize<List<DateTimeOffset>>(state.OccurrenceTimestampsJson) ?? new List<DateTimeOffset>();

    private async Task<RuleRuntimeState> GetOrCreateRuntimeStateAsync(Guid ruleId, Guid deviceId, CancellationToken ct)
    {
        var state = await _db.RuleRuntimeStates.FirstOrDefaultAsync(s => s.AlarmRuleId == ruleId && s.DeviceId == deviceId, ct);
        if (state is null)
        {
            state = new RuleRuntimeState { AlarmRuleId = ruleId, DeviceId = deviceId };
            _db.RuleRuntimeStates.Add(state);
        }
        return state;
    }

    private static bool EvaluateThresholdCondition(AlarmRule rule, Dictionary<string, string> context, double cpu, double mem, double disk)
    {
        if (rule.ConditionsJson is not null)
        {
            var node = RuleConditionSerializer.Deserialize(rule.ConditionsJson);
            if (node is not null) return new RuleConditionEvaluator().Evaluate(node, context, Array.Empty<RecentEventInfo>());
        }

        var threshold = rule.ThresholdValue ?? 90;
        return rule.TriggerEventType switch
        {
            EventType.HIGH_CPU => cpu > threshold,
            EventType.HIGH_MEMORY => mem > threshold,
            EventType.DISK_ALMOST_FULL => disk > threshold,
            _ => false
        };
    }

    private static string FriendlyMessage(EventType eventType, AlarmRule rule) =>
        $"{FriendlyEventName(eventType)} sostenido por al menos {rule.DurationMinutes} minutos";

    private async Task<int> ComputeHealthScoreAsync(Device device, CancellationToken ct)
    {
        var activeAlarms = await _db.Alarms
            .Where(a => a.DeviceId == device.Id && !TerminalStatuses.Contains(a.Status) && a.Status != AlarmStatus.SUPPRESSED && a.Status != AlarmStatus.MAINTENANCE)
            .Select(a => a.Severity)
            .ToListAsync(ct);

        return HealthScoreCalculator.Calculate(
            device.IsOnline,
            activeAlarms.Count(s => s == Severity.CRITICAL),
            activeAlarms.Count(s => s == Severity.DEGRADED),
            activeAlarms.Count(s => s == Severity.WARNING),
            device.LastCpuPercent, device.LastMemoryPercent, device.LastDiskPercent);
    }

    private static DeviceStatus MapEventToDeviceStatus(EventType eventType, Severity severity, DeviceStatus current)
    {
        if (current is DeviceStatus.MAINTENANCE or DeviceStatus.RETIRED) return current;

        return eventType switch
        {
            EventType.DEVICE_OFFLINE => DeviceStatus.OFFLINE,
            EventType.DOOR_OPEN or EventType.VAULT_OPEN_AFTER_HOURS or EventType.POSSIBLE_PHYSICAL_ATTACK => DeviceStatus.SECURITY_LOCK,
            EventType.DENOMINATION_DEPLETED or EventType.CASSETTE_FULL => DeviceStatus.PARTIAL_SERVICE,
            _ => severity switch
            {
                Severity.CRITICAL => DeviceStatus.OUT_OF_SERVICE,
                Severity.DEGRADED => DeviceStatus.DEGRADED,
                Severity.WARNING => DeviceStatus.ONLINE_WITH_WARNING,
                _ => current
            }
        };
    }

    private static string FriendlyEventName(EventType eventType) => eventType switch
    {
        EventType.PRINTER_JAM => "Impresora atascada",
        EventType.PRINTER_OUT_OF_PAPER => "Impresora sin papel",
        EventType.RECYCLER_DISCONNECTED => "Reciclador desconectado",
        EventType.BILL_JAM => "Atasco de billetes",
        EventType.CASSETTE_ALMOST_FULL => "Casete casi lleno",
        EventType.CASSETTE_FULL => "Casete lleno",
        EventType.DENOMINATION_DEPLETED => "Denominacion agotada",
        EventType.DOOR_OPEN => "Puerta abierta fuera de horario",
        EventType.VAULT_OPEN_AFTER_HOURS => "Boveda abierta fuera de horario",
        EventType.ABNORMAL_VIBRATION => "Vibracion anormal",
        EventType.EXTREME_TEMPERATURE => "Temperatura extrema",
        EventType.POWER_LOSS => "Posible ataque fisico (vibracion + temperatura + perdida de energia)",
        EventType.POSSIBLE_PHYSICAL_ATTACK => "Posible ataque fisico",
        EventType.APPLICATION_STOPPED => "Aplicacion detenida",
        EventType.SERVICE_STOPPED => "Servicio detenido",
        EventType.HIGH_CPU => "CPU elevada",
        EventType.HIGH_MEMORY => "Memoria elevada",
        EventType.DISK_ALMOST_FULL => "Disco casi lleno",
        EventType.INTERMITTENT_COMMUNICATION => "Comunicacion intermitente",
        EventType.DEVICE_OFFLINE => "Equipo sin heartbeat",
        EventType.MAINTENANCE_OVERDUE => "Mantenimiento vencido",
        _ => eventType.ToString()
    };
}
