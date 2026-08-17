using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Incidents;
using VsafeMonitor.Tests.TestSupport;
using Xunit;

namespace VsafeMonitor.Tests.Integration;

public class IncidentServiceTests
{
    private static (Incident Incident, IncidentService Service, VsafeMonitor.Infrastructure.Persistence.VsafeDbContext Db, User User) CreateOpenIncident()
    {
        var db = TestDbContextFactory.Create();
        var (client, branch, _, device, monitorista) = TestEntityBuilder.SeedBaseGraph(db);
        var rule = TestEntityBuilder.BillJamRule();
        db.AlarmRules.Add(rule);

        var deviceEvent = new DeviceEvent { DeviceId = device.Id, EventType = EventType.BILL_JAM, Severity = Severity.CRITICAL, Message = "x", OccurredAt = DateTimeOffset.UtcNow };
        db.DeviceEvents.Add(deviceEvent);

        var alarm = new Alarm
        {
            DeviceId = device.Id, AlarmRuleId = rule.Id, DeviceEventId = deviceEvent.Id, Code = rule.Code,
            Severity = Severity.CRITICAL, Status = AlarmStatus.NEW, Message = "Atasco", RaisedAt = DateTimeOffset.UtcNow,
            SlaDueAt = DateTimeOffset.UtcNow.AddMinutes(30)
        };
        db.Alarms.Add(alarm);

        var now = DateTimeOffset.UtcNow;
        var incident = new Incident
        {
            FolioNumber = "INC-TEST-0001",
            Title = "Atasco de billetes - equipo de prueba",
            SourceAlarmId = alarm.Id,
            DeviceId = device.Id,
            ClientId = client.Id,
            BranchId = branch.Id,
            Severity = Severity.CRITICAL,
            Status = IncidentStatus.OPEN,
            OpenedAt = now,
            SlaTargetMinutes = 30,
            SlaDueAt = now.AddMinutes(30)
        };
        db.Incidents.Add(incident);
        db.SaveChanges();

        var service = new IncidentService(db, new FakeRealtimeNotifier());
        return (incident, service, db, monitorista);
    }

    [Fact]
    public async Task AssignAsync_OpenIncident_MovesToInProgress()
    {
        var (incident, service, db, user) = CreateOpenIncident();

        await service.AssignAsync(incident.Id, user.Id, user.Id);

        var reloaded = db.Incidents.Single(i => i.Id == incident.Id);
        Assert.Equal(IncidentStatus.IN_PROGRESS, reloaded.Status);
        Assert.Equal(user.Id, reloaded.AssignedToUserId);
        Assert.NotNull(reloaded.FirstResponseAt);
    }

    [Fact]
    public async Task StartSlaPause_ExtendsSlaDueAtByPausedDuration_WhenEnded()
    {
        var (incident, service, db, user) = CreateOpenIncident();
        var originalDueAt = incident.SlaDueAt;

        var pauseId = await service.StartSlaPauseAsync(incident.Id, SlaPauseReason.WAITING_FOR_PART, "Esperando refaccion", user.Id);

        var pause = db.SlaPauses.Single(p => p.Id == pauseId);
        Assert.Null(pause.EndedAt);

        // Simula que la pausa duro 120 minutos retrocediendo StartedAt (InMemory no controla el reloj real).
        pause.StartedAt = DateTimeOffset.UtcNow.AddMinutes(-120);
        db.SaveChanges();

        await service.EndSlaPauseAsync(incident.Id, pauseId, user.Id);

        var reloaded = db.Incidents.Single(i => i.Id == incident.Id);
        Assert.True(reloaded.PausedMinutesTotal >= 119);
        Assert.True(reloaded.SlaDueAt > originalDueAt); // el SLA se corre hacia adelante por el tiempo pausado
    }

    [Fact]
    public async Task StartSlaPause_WhileAlreadyPaused_Throws()
    {
        var (incident, service, _, user) = CreateOpenIncident();

        await service.StartSlaPauseAsync(incident.Id, SlaPauseReason.CUSTOMER_WAIT, null, user.Id);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.StartSlaPauseAsync(incident.Id, SlaPauseReason.NO_ACCESS, null, user.Id));
    }

    [Fact]
    public async Task AddComment_And_AddEvidence_ArePersisted()
    {
        var (incident, service, db, user) = CreateOpenIncident();

        await service.AddCommentAsync(incident.Id, user.Id, "Se contacto al cliente");
        await service.AddEvidenceAsync(incident.Id, user.Id, "Foto del atasco", "https://example.test/evidence.jpg");

        Assert.Single(db.IncidentComments);
        Assert.Single(db.IncidentEvidenceItems);
    }

    [Fact]
    public async Task CloseAsync_SetsResolvedAndClosedTimestamps_AndComputesSlaBreach()
    {
        var (incident, service, db, user) = CreateOpenIncident();
        // SLA de 30 min ya vencido para forzar incumplimiento.
        incident.SlaDueAt = DateTimeOffset.UtcNow.AddMinutes(-5);
        db.SaveChanges();

        await service.CloseAsync(incident.Id, "Resuelto en sitio", user.Id);

        var reloaded = db.Incidents.Single(i => i.Id == incident.Id);
        Assert.Equal(IncidentStatus.CLOSED, reloaded.Status);
        Assert.NotNull(reloaded.ClosedAt);
        Assert.NotNull(reloaded.ResolvedAt);
        Assert.True(reloaded.SlaBreached);
    }
}
