using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Rules;
using VsafeMonitor.Tests.TestSupport;
using Xunit;

namespace VsafeMonitor.Tests.Integration;

public class AlarmActionServiceTests
{
    private static (Alarm Alarm, AlarmActionService Service, VsafeMonitor.Infrastructure.Persistence.VsafeDbContext Db, User User) CreateAlarmInStatus(AlarmStatus status)
    {
        var db = TestDbContextFactory.Create();
        var (_, _, _, device, monitorista) = TestEntityBuilder.SeedBaseGraph(db);
        var rule = TestEntityBuilder.BillJamRule();
        db.AlarmRules.Add(rule);

        var deviceEvent = new DeviceEvent { DeviceId = device.Id, EventType = EventType.BILL_JAM, Severity = Severity.CRITICAL, Message = "x", OccurredAt = DateTimeOffset.UtcNow };
        db.DeviceEvents.Add(deviceEvent);

        var alarm = new Alarm
        {
            DeviceId = device.Id,
            AlarmRuleId = rule.Id,
            DeviceEventId = deviceEvent.Id,
            Code = rule.Code,
            Severity = Severity.CRITICAL,
            Status = status,
            Message = "Atasco de billetes",
            RaisedAt = DateTimeOffset.UtcNow,
            SlaDueAt = DateTimeOffset.UtcNow.AddMinutes(30)
        };
        db.Alarms.Add(alarm);
        db.SaveChanges();

        var service = new AlarmActionService(db, new FakeRealtimeNotifier());
        return (alarm, service, db, monitorista);
    }

    [Fact]
    public async Task AcknowledgeAsync_FromNew_TransitionsToAcknowledged_AndRecordsTransition()
    {
        var (alarm, service, db, user) = CreateAlarmInStatus(AlarmStatus.NEW);

        await service.AcknowledgeAsync(alarm.Id, user.Id, "Revisando");

        var reloaded = db.Alarms.Single(a => a.Id == alarm.Id);
        Assert.Equal(AlarmStatus.ACKNOWLEDGED, reloaded.Status);
        Assert.Equal(user.Id, reloaded.AcknowledgedByUserId);
        Assert.NotNull(reloaded.AcknowledgedAt);

        var transition = Assert.Single(db.AlarmStateTransitions);
        Assert.Equal(AlarmStatus.NEW, transition.FromStatus);
        Assert.Equal(AlarmStatus.ACKNOWLEDGED, transition.ToStatus);
        Assert.Equal(user.Id, transition.PerformedByUserId);
        Assert.Equal("Revisando", transition.Comment);
    }

    [Fact]
    public async Task AcknowledgeAsync_FromClosed_ThrowsInvalidTransition()
    {
        var (alarm, service, _, user) = CreateAlarmInStatus(AlarmStatus.CLOSED);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => service.AcknowledgeAsync(alarm.Id, user.Id));
        Assert.Contains("invalida", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task FullLifecycle_NewToClosedToReopened_AllTransitionsValid()
    {
        var (alarm, service, db, user) = CreateAlarmInStatus(AlarmStatus.NEW);

        await service.AcknowledgeAsync(alarm.Id, user.Id);
        await service.StartDiagnosisAsync(alarm.Id, user.Id);
        await service.ResolveAsync(alarm.Id, user.Id);
        await service.CloseAsync(alarm.Id, user.Id);
        await service.ReopenAsync(alarm.Id, user.Id, "El cliente reporto que la falla persiste");

        var reloaded = db.Alarms.Single(a => a.Id == alarm.Id);
        Assert.Equal(AlarmStatus.REOPENED, reloaded.Status);
        Assert.Equal(5, db.AlarmStateTransitions.Count());
    }

    [Fact]
    public async Task SilenceAsync_SetsSuppressedStatusAndSilencedUntil()
    {
        var (alarm, service, db, user) = CreateAlarmInStatus(AlarmStatus.NEW);

        await service.SilenceAsync(alarm.Id, 45, user.Id, "Ruido conocido");

        var reloaded = db.Alarms.Single(a => a.Id == alarm.Id);
        Assert.Equal(AlarmStatus.SUPPRESSED, reloaded.Status);
        Assert.NotNull(reloaded.SilencedUntil);
        Assert.True(reloaded.SilencedUntil > DateTimeOffset.UtcNow.AddMinutes(40));
    }

    [Fact]
    public async Task MarkFalsePositiveAsync_FromNew_Succeeds()
    {
        var (alarm, service, db, user) = CreateAlarmInStatus(AlarmStatus.NEW);

        await service.MarkFalsePositiveAsync(alarm.Id, user.Id, "Sensor descalibrado");

        Assert.Equal(AlarmStatus.FALSE_POSITIVE, db.Alarms.Single(a => a.Id == alarm.Id).Status);
    }
}
