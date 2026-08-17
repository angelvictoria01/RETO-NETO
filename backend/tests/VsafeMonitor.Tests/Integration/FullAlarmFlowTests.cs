using Microsoft.Extensions.Logging.Abstractions;
using VsafeMonitor.Application.Incidents;
using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Incidents;
using VsafeMonitor.Infrastructure.Rules;
using VsafeMonitor.Tests.TestSupport;
using Xunit;

namespace VsafeMonitor.Tests.Integration;

/// <summary>
/// Reproduce a nivel de servicio el flujo completo demostrable: evento -> regla -> alarma ->
/// tiempo real -> reconocer -> asignar -> incidente -> ticket -> diagnostico -> normalizacion ->
/// resolver -> cerrar -> SLA -> auditoria. Equivalente de backend al escenario de atasco de
/// billetes ejecutado en vivo contra Docker Compose.
/// </summary>
public class FullAlarmFlowTests
{
    [Fact]
    public async Task BillJamScenario_EndToEnd_ProducesConsistentAlarmIncidentTicketAndAudit()
    {
        using var db = TestDbContextFactory.Create();
        var (_, _, _, device, monitorista) = TestEntityBuilder.SeedBaseGraph(db);
        var rule = TestEntityBuilder.BillJamRule();
        db.AlarmRules.Add(rule);
        await db.SaveChangesAsync();

        var notifier = new FakeRealtimeNotifier();
        var engine = new AlarmEngineService(db, notifier, new RuleConditionEvaluator(), NullLogger<AlarmEngineService>.Instance);
        var alarmActions = new AlarmActionService(db, notifier);
        var incidents = new IncidentService(db, notifier);
        var tickets = new TicketService(db, notifier);

        var t0 = DateTimeOffset.UtcNow;

        // 3-7: el simulador publica el evento, el backend lo guarda, el motor de reglas genera la alarma.
        await engine.ProcessDeviceEventAsync(device.Id, EventType.BILL_JAM, Severity.CRITICAL, "Atasco de billetes en el transporte", null, t0);

        var alarm = Assert.Single(db.Alarms);
        Assert.Equal(AlarmStatus.NEW, alarm.Status);
        Assert.Contains(alarm.Id, notifier.AlarmRaised); // 7: SignalR notificado

        var incident = Assert.Single(db.Incidents);
        Assert.Equal(IncidentStatus.OPEN, incident.Status);

        // 9: un monitorista reconoce la alarma.
        await alarmActions.AcknowledgeAsync(alarm.Id, monitorista.Id, "Investigando", CancellationToken.None);
        Assert.Equal(AlarmStatus.ACKNOWLEDGED, db.Alarms.Single().Status);
        Assert.Equal(IncidentStatus.IN_PROGRESS, db.Incidents.Single().Status); // reconocer mueve el incidente a en progreso

        // 10: se asigna un responsable al incidente.
        await incidents.AssignAsync(incident.Id, monitorista.Id, monitorista.Id, "Asignado para atencion");
        Assert.Equal(monitorista.Id, db.Incidents.Single().AssignedToUserId);

        // 11: se crea un ticket formal.
        var ticketId = await tickets.CreateAsync(new CreateTicketRequest(incident.Id, "Atencion: atasco de billetes", "CRITICAL", "REMOTE", monitorista.Id, monitorista.Id));
        Assert.Single(db.Tickets);

        // 12-13: diagnostico remoto simulado (representado por el ticket en progreso).
        await tickets.UpdateAsync(ticketId, "Diagnostico remoto sin hallazgos adicionales", "Se solicito reinicio del modulo reciclador", monitorista.Id);
        Assert.Equal(Domain.Enums.TicketStatus.IN_PROGRESS, db.Tickets.Single().Status);

        // 14-15: el equipo responde y la falla se normaliza (RECOVERY).
        var t1 = t0.AddMinutes(8);
        await engine.ProcessDeviceEventAsync(device.Id, EventType.RECOVERY, Severity.NORMAL, "Condicion normalizada", null, t1, relatedEventType: EventType.BILL_JAM);

        Assert.Equal(AlarmStatus.RESOLVED, db.Alarms.Single().Status); // 16: alarma resuelta
        Assert.Equal(IncidentStatus.RESOLVED, db.Incidents.Single().Status);

        // 17: se cierra el incidente y 18: se calcula el SLA.
        await incidents.CloseAsync(incident.Id, "Resuelto de forma remota, dentro del SLA", monitorista.Id);
        var closedIncident = db.Incidents.Single();
        Assert.Equal(IncidentStatus.CLOSED, closedIncident.Status);
        Assert.NotNull(closedIncident.ResolutionMinutes);
        Assert.False(closedIncident.SlaBreached); // se resolvio en 8 min contra un SLA de 30 min

        await tickets.CloseAsync(ticketId, "Componente reiniciado, verificado en telemetria", monitorista.Id);
        Assert.Equal(Domain.Enums.TicketStatus.CLOSED, db.Tickets.Single().Status);

        await alarmActions.CloseAsync(alarm.Id, monitorista.Id, "Cierre tras resolucion del incidente");
        Assert.Equal(AlarmStatus.CLOSED, db.Alarms.Single().Status);

        // 19-20: toda la actividad quedo en la linea de tiempo de auditoria bajo el mismo CorrelationId.
        var auditTrail = db.AuditLogEntries.Where(a => a.CorrelationId == alarm.CorrelationId).OrderBy(a => a.PerformedAt).ToList();
        Assert.Contains(auditTrail, a => a.EntityType == "DeviceEvent" && a.Action == "CREATED");
        Assert.Contains(auditTrail, a => a.EntityType == "Alarm" && a.Action == "RAISED");
        Assert.Contains(auditTrail, a => a.EntityType == "Incident" && a.Action == "OPENED");
        Assert.Contains(auditTrail, a => a.EntityType == "Ticket" && a.Action == "CREATED");
        Assert.Contains(auditTrail, a => a.EntityType == "Incident" && a.Action == "CLOSED");
        Assert.True(auditTrail.Count >= 5);

        // El estado de transiciones de la alarma tambien quedo completo.
        var transitions = db.AlarmStateTransitions.Where(t => t.AlarmId == alarm.Id).OrderBy(t => t.PerformedAt).Select(t => t.ToStatus).ToList();
        Assert.Contains(AlarmStatus.ACKNOWLEDGED, transitions);
        Assert.Contains(AlarmStatus.RESOLVED, transitions);
        Assert.Contains(AlarmStatus.CLOSED, transitions);

        // El tiempo real se disparo en cada paso relevante.
        Assert.Contains(incident.Id, notifier.IncidentUpdated);
        Assert.Contains(ticketId, notifier.TicketUpdated);
    }
}
