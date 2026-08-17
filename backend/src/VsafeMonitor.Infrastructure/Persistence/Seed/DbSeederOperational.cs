using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Audit;
using VsafeMonitor.Infrastructure.Common;

namespace VsafeMonitor.Infrastructure.Persistence.Seed;

public static partial class DbSeeder
{
    private static async Task SeedOperationalDataAsync(
        VsafeDbContext db, List<Device> devices, List<User> users, List<AlarmRule> rules, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var monitorista = users.First(u => u.Role == UserRole.MONITORISTA);
        var soporte = users.First(u => u.Role == UserRole.SOPORTE);
        var supervisor = users.First(u => u.Role == UserRole.SUPERVISOR);
        var recipients = users.Where(u => u.Role is UserRole.MONITORISTA or UserRole.SUPERVISOR).ToList();
        var ruleByCode = rules.ToDictionary(r => r.Code);

        Device? ByStatus(DeviceStatus s) => devices.FirstOrDefault(d => d.Status == s);

        // 1) Alarma NEW (recien levantada, sin reconocer) -> Incidente OPEN, sin ticket todavia.
        //    Este es el escenario que el simulador puede reproducir en vivo durante la demo.
        var degraded = ByStatus(DeviceStatus.DEGRADED) ?? devices[0];
        await CreateScenarioAsync(db, degraded, ruleByCode["R06-PRINTER-JAM"],
            "Atasco detectado en modulo de impresion", now.AddMinutes(-8),
            AlarmStatus.NEW, IncidentStatus.OPEN, recipients, null, null, false, ct);

        // 2) Alarma ACKNOWLEDGED -> Incidente IN_PROGRESS, con ticket abierto y diagnostico remoto pendiente.
        var warning = ByStatus(DeviceStatus.ONLINE_WITH_WARNING) ?? devices[1];
        await CreateScenarioAsync(db, warning, ruleByCode["R10-CASSETTE-FULL"],
            "Casete lleno, requiere atencion", now.AddHours(-3),
            AlarmStatus.ACKNOWLEDGED, IncidentStatus.IN_PROGRESS, recipients, monitorista, soporte, true, ct);

        // 3) Alarma critica activa -> Incidente OPEN de alta severidad (fuera de servicio).
        var outOfService = ByStatus(DeviceStatus.OUT_OF_SERVICE) ?? devices[2];
        await CreateScenarioAsync(db, outOfService, ruleByCode["R18-RECYCLER-DISC"],
            "Modulo reciclador no responde", now.AddMinutes(-20),
            AlarmStatus.NEW, IncidentStatus.OPEN, recipients, null, null, false, ct);

        // 4) Equipo offline -> alarma critica activa, incidente OPEN (SLA 30 min, cerca de vencer).
        var offline = ByStatus(DeviceStatus.OFFLINE) ?? devices[3];
        await CreateScenarioAsync(db, offline, ruleByCode["R01-OFFLINE-5MIN"],
            "Equipo sin comunicacion", now.AddMinutes(-25),
            AlarmStatus.NEW, IncidentStatus.OPEN, recipients, null, null, false, ct);

        // 5) Seguridad: boveda -> incidente critico reconocido por supervisor, ticket en curso.
        var securityLock = ByStatus(DeviceStatus.SECURITY_LOCK) ?? devices[4];
        await CreateScenarioAsync(db, securityLock, ruleByCode["R12-VAULT-AFTERHOURS"],
            "Boveda abierta fuera de horario operativo", now.AddMinutes(-12),
            AlarmStatus.ACKNOWLEDGED, IncidentStatus.IN_PROGRESS, recipients, supervisor, supervisor, true, ct);

        // 6) Historial resuelto (falla normalizada, alarma resuelta, incidente resuelto pero no cerrado).
        var partial = ByStatus(DeviceStatus.PARTIAL_SERVICE) ?? devices[5];
        await CreateScenarioAsync(db, partial, ruleByCode["R19-DENOMINATION"],
            "Denominacion agotada en dispensado", now.AddHours(-20),
            AlarmStatus.RESOLVED, IncidentStatus.RESOLVED, recipients, monitorista, soporte, true, ct,
            resolvedAt: now.AddHours(-18));

        // 7) Historial completamente cerrado (flujo completo con SLA cumplido) - para linea de tiempo.
        var onlineForHistory = devices.FirstOrDefault(d => d.Status == DeviceStatus.ONLINE && d != degraded) ?? devices[6];
        await CreateScenarioAsync(db, onlineForHistory, ruleByCode["R16-VIBRATION"],
            "Vibracion fuera de rango normal", now.AddDays(-3),
            AlarmStatus.CLOSED, IncidentStatus.CLOSED, recipients, monitorista, soporte, true, ct,
            resolvedAt: now.AddDays(-3).AddMinutes(30), closedAt: now.AddDays(-3).AddMinutes(45));

        // 8) Segundo historico cerrado, SLA incumplido (para mostrar metrica de incumplimiento).
        var onlineForHistory2 = devices.LastOrDefault(d => d.Status == DeviceStatus.ONLINE) ?? devices[7];
        await CreateScenarioAsync(db, onlineForHistory2, ruleByCode["R04-APP-STOPPED"],
            "El proceso principal de la aplicacion dejo de responder", now.AddDays(-6),
            AlarmStatus.CLOSED, IncidentStatus.CLOSED, recipients, soporte, soporte, true, ct,
            resolvedAt: now.AddDays(-6).AddHours(10), closedAt: now.AddDays(-6).AddHours(11));

        await db.SaveChangesAsync(ct);
    }

    private static readonly string[] SupportGroups = { "Soporte Nivel 1", "Soporte Nivel 2", "Ingenieria de Campo" };

    private static async Task CreateScenarioAsync(
        VsafeDbContext db, Device device, AlarmRule rule, string message, DateTimeOffset raisedAt,
        AlarmStatus alarmStatus, IncidentStatus incidentStatus, List<User> alertRecipients,
        User? acknowledgedBy, User? assignedTo, bool withTicket, CancellationToken ct,
        DateTimeOffset? resolvedAt = null, DateTimeOffset? closedAt = null)
    {
        var correlationId = Guid.NewGuid();

        var deviceEvent = new DeviceEvent
        {
            DeviceId = device.Id,
            EventType = rule.TriggerEventType,
            Severity = rule.ResultingSeverity,
            Message = message,
            OccurredAt = raisedAt,
            CorrelationId = correlationId
        };
        db.DeviceEvents.Add(deviceEvent);
        AuditHelper.Log(db, nameof(DeviceEvent), deviceEvent.Id, "CREATED", null, correlationId, message);

        var slaDueAt = Application.Common.SlaCalculator.DueAt(raisedAt, rule.SlaTargetMinutes);
        var alarm = new Alarm
        {
            DeviceId = device.Id,
            AlarmRuleId = rule.Id,
            DeviceEventId = deviceEvent.Id,
            Code = rule.Code,
            Severity = rule.ResultingSeverity,
            Priority = rule.DefaultPriority,
            Status = alarmStatus,
            AssignedToUserId = assignedTo?.Id,
            Message = message,
            RaisedAt = raisedAt,
            SlaDueAt = slaDueAt,
            CorrelationId = correlationId
        };
        if (acknowledgedBy is not null)
        {
            alarm.AcknowledgedByUserId = acknowledgedBy.Id;
            alarm.AcknowledgedAt = raisedAt.AddMinutes(5);
        }
        if (resolvedAt is not null) alarm.ResolvedAt = resolvedAt;
        if (closedAt is not null) alarm.ClosedAt = closedAt;

        db.Alarms.Add(alarm);
        AuditHelper.Log(db, nameof(Alarm), alarm.Id, "RAISED", null, correlationId, message);
        db.AlarmStateTransitions.Add(new AlarmStateTransition { AlarmId = alarm.Id, FromStatus = AlarmStatus.NEW, ToStatus = AlarmStatus.NEW, PerformedByUserId = null, Comment = "Alarma generada por el motor de reglas", PerformedAt = raisedAt });
        if (acknowledgedBy is not null)
        {
            AuditHelper.Log(db, nameof(Alarm), alarm.Id, "ACKNOWLEDGED", acknowledgedBy.Id, correlationId);
            db.AlarmStateTransitions.Add(new AlarmStateTransition { AlarmId = alarm.Id, FromStatus = AlarmStatus.NEW, ToStatus = AlarmStatus.ACKNOWLEDGED, PerformedByUserId = acknowledgedBy.Id, Comment = "Reconocida por monitorista", PerformedAt = alarm.AcknowledgedAt!.Value });
        }
        if (resolvedAt is not null)
        {
            AuditHelper.Log(db, nameof(Alarm), alarm.Id, "RESOLVED", null, correlationId, "Condicion normalizada");
            db.AlarmStateTransitions.Add(new AlarmStateTransition { AlarmId = alarm.Id, FromStatus = acknowledgedBy is not null ? AlarmStatus.ACKNOWLEDGED : AlarmStatus.NEW, ToStatus = AlarmStatus.RESOLVED, PerformedByUserId = null, Comment = "Condicion normalizada", PerformedAt = resolvedAt.Value });
        }
        if (closedAt is not null)
        {
            AuditHelper.Log(db, nameof(Alarm), alarm.Id, "CLOSED", assignedTo?.Id, correlationId, "Cierre demo");
            db.AlarmStateTransitions.Add(new AlarmStateTransition { AlarmId = alarm.Id, FromStatus = AlarmStatus.RESOLVED, ToStatus = AlarmStatus.CLOSED, PerformedByUserId = assignedTo?.Id, Comment = "Cierre demo", PerformedAt = closedAt.Value });
        }

        foreach (var recipient in alertRecipients)
        {
            db.Alerts.Add(new Alert
            {
                AlarmId = alarm.Id,
                RecipientUserId = recipient.Id,
                Channel = AlertChannel.IN_APP,
                SentAt = raisedAt,
                ReadAt = acknowledgedBy is not null ? raisedAt.AddMinutes(4) : null,
                CorrelationId = correlationId
            });
        }

        if (rule.AutoCreateIncident)
        {
            var incident = new Incident
            {
                FolioNumber = FolioGenerator.Generate("INC", raisedAt),
                Title = $"{rule.Name} - {device.Name}",
                Description = message,
                SourceAlarmId = alarm.Id,
                DeviceId = device.Id,
                ClientId = device.ClientId,
                BranchId = device.BranchId,
                Severity = rule.ResultingSeverity,
                Priority = rule.DefaultPriority,
                Status = incidentStatus,
                OpenedAt = raisedAt,
                SlaTargetMinutes = rule.SlaTargetMinutes,
                SlaDueAt = slaDueAt,
                CorrelationId = correlationId,
                AssignedToUserId = assignedTo?.Id,
                SupportGroup = assignedTo is not null ? SupportGroups[Rng.Next(SupportGroups.Length)] : null,
                AcknowledgedAt = acknowledgedBy is not null ? raisedAt.AddMinutes(5) : null,
                FirstResponseAt = assignedTo is not null ? raisedAt.AddMinutes(6) : null
            };
            if (resolvedAt is not null)
            {
                incident.ResolvedAt = resolvedAt;
                incident.ResolutionMinutes = (resolvedAt.Value - raisedAt).TotalMinutes;
                incident.SlaBreached = Application.Common.SlaCalculator.IsBreached(slaDueAt, resolvedAt, resolvedAt.Value);
                incident.Diagnosis = "Diagnostico remoto confirmo la causa reportada por el equipo.";
                incident.RootCause = "Condicion operativa normalizada tras intervencion.";
                incident.Solution = "Se aplico el procedimiento estandar de remediacion remota.";
            }
            if (closedAt is not null) incident.ClosedAt = closedAt;

            db.Incidents.Add(incident);
            db.IncidentAlarms.Add(new IncidentAlarm { Incident = incident, Alarm = alarm });
            AuditHelper.Log(db, nameof(Incident), incident.Id, "OPENED", null, correlationId, message);
            if (assignedTo is not null)
                AuditHelper.Log(db, nameof(Incident), incident.Id, "ASSIGNED", assignedTo.Id, correlationId);
            if (resolvedAt is not null)
                AuditHelper.Log(db, nameof(Incident), incident.Id, "RESOLVED", assignedTo?.Id, correlationId);
            if (closedAt is not null)
                AuditHelper.Log(db, nameof(Incident), incident.Id, "CLOSED", assignedTo?.Id, correlationId, "Cierre demo");

            if (withTicket)
            {
                var ticket = new Ticket
                {
                    TicketNumber = FolioGenerator.Generate("TCK", raisedAt),
                    IncidentId = incident.Id,
                    Subject = $"Atencion: {message}",
                    Status = closedAt is not null ? TicketStatus.CLOSED : incidentStatus == IncidentStatus.RESOLVED ? TicketStatus.RESOLVED : TicketStatus.IN_PROGRESS,
                    Priority = rule.ResultingSeverity == Severity.CRITICAL ? TicketPriority.CRITICAL : rule.ResultingSeverity == Severity.DEGRADED ? TicketPriority.HIGH : TicketPriority.MEDIUM,
                    ServiceType = TicketServiceType.REMOTE,
                    CreatedByUserId = (acknowledgedBy ?? assignedTo)!.Id,
                    AssignedToUserId = assignedTo?.Id,
                    ScheduledDate = raisedAt.AddMinutes(10),
                    ArrivalDate = closedAt is not null ? raisedAt.AddMinutes(12) : null,
                    CompletionDate = closedAt is not null ? raisedAt.AddMinutes(20) : null,
                    Diagnosis = closedAt is not null ? "Diagnostico remoto ejecutado sin hallazgos adicionales." : null,
                    Activities = closedAt is not null ? "Reinicio de componente afectado y verificacion de telemetria." : null,
                    ClosedAt = closedAt,
                    ResolutionNotes = closedAt is not null ? "Resuelto en sitio por soporte tecnico VSAFE." : null,
                    CorrelationId = correlationId
                };
                db.Tickets.Add(ticket);
                AuditHelper.Log(db, nameof(Ticket), ticket.Id, "CREATED", ticket.CreatedByUserId, correlationId, ticket.Subject);
                if (closedAt is not null)
                    AuditHelper.Log(db, nameof(Ticket), ticket.Id, "CLOSED", assignedTo?.Id, correlationId);

                if (assignedTo is not null)
                {
                    db.RemoteActions.Add(new RemoteAction
                    {
                        DeviceId = device.Id,
                        IncidentId = incident.Id,
                        ActionType = RemoteActionType.REMOTE_DIAGNOSTIC,
                        Status = closedAt is not null ? RemoteActionStatus.COMPLETED : RemoteActionStatus.SENT,
                        RequestedByUserId = assignedTo.Id,
                        RequestedAt = raisedAt.AddMinutes(6),
                        SentAt = raisedAt.AddMinutes(6),
                        AckedAt = closedAt is not null ? raisedAt.AddMinutes(8) : null,
                        CompletedAt = closedAt is not null ? raisedAt.AddMinutes(15) : null,
                        ResultMessage = closedAt is not null ? "Diagnostico OK, componente reiniciado." : null,
                        CorrelationId = correlationId
                    });
                }
            }
        }

        await Task.CompletedTask;
    }
}
