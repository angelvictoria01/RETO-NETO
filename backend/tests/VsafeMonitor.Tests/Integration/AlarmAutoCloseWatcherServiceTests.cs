using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Rules;
using VsafeMonitor.Tests.TestSupport;
using Xunit;

namespace VsafeMonitor.Tests.Integration;

public class AlarmAutoCloseWatcherServiceTests
{
    [Fact]
    public async Task CloseEligibleAlarms_ResolvedPastAutoCloseWindow_GetsClosed()
    {
        using var db = TestDbContextFactory.Create();
        var (_, _, _, device, _) = TestEntityBuilder.SeedBaseGraph(db);
        var rule = TestEntityBuilder.BillJamRule();
        rule.AutoCloseAfterMinutes = 15;
        db.AlarmRules.Add(rule);

        var deviceEvent = new DeviceEvent { DeviceId = device.Id, EventType = EventType.BILL_JAM, Severity = Severity.CRITICAL, Message = "x", OccurredAt = DateTimeOffset.UtcNow };
        db.DeviceEvents.Add(deviceEvent);

        var now = DateTimeOffset.UtcNow;
        var alarm = new Alarm
        {
            DeviceId = device.Id,
            AlarmRuleId = rule.Id,
            DeviceEventId = deviceEvent.Id,
            Code = rule.Code,
            Severity = Severity.CRITICAL,
            Status = AlarmStatus.RESOLVED,
            Message = "Resuelta",
            RaisedAt = now.AddMinutes(-30),
            ResolvedAt = now.AddMinutes(-20), // 20 min desde la resolucion, ventana de auto-cierre es 15 min
            SlaDueAt = now
        };
        db.Alarms.Add(alarm);
        await db.SaveChangesAsync();

        var notifier = new FakeRealtimeNotifier();
        var closedCount = await AlarmAutoCloseWatcherService.CloseEligibleAlarmsAsync(db, notifier, now);

        Assert.Equal(1, closedCount);
        var reloaded = db.Alarms.Single();
        Assert.Equal(AlarmStatus.CLOSED, reloaded.Status);
        Assert.NotNull(reloaded.ClosedAt);
        Assert.Contains(alarm.Id, notifier.AlarmUpdated);
        Assert.Single(db.AlarmStateTransitions);
    }

    [Fact]
    public async Task CloseEligibleAlarms_ResolvedBeforeWindowElapsed_StaysResolved()
    {
        using var db = TestDbContextFactory.Create();
        var (_, _, _, device, _) = TestEntityBuilder.SeedBaseGraph(db);
        var rule = TestEntityBuilder.BillJamRule();
        rule.AutoCloseAfterMinutes = 60;
        db.AlarmRules.Add(rule);

        var deviceEvent = new DeviceEvent { DeviceId = device.Id, EventType = EventType.BILL_JAM, Severity = Severity.CRITICAL, Message = "x", OccurredAt = DateTimeOffset.UtcNow };
        db.DeviceEvents.Add(deviceEvent);

        var now = DateTimeOffset.UtcNow;
        var alarm = new Alarm
        {
            DeviceId = device.Id,
            AlarmRuleId = rule.Id,
            DeviceEventId = deviceEvent.Id,
            Code = rule.Code,
            Severity = Severity.CRITICAL,
            Status = AlarmStatus.RESOLVED,
            Message = "Resuelta",
            RaisedAt = now.AddMinutes(-10),
            ResolvedAt = now.AddMinutes(-5), // solo 5 min desde la resolucion, ventana es 60 min
            SlaDueAt = now
        };
        db.Alarms.Add(alarm);
        await db.SaveChangesAsync();

        var closedCount = await AlarmAutoCloseWatcherService.CloseEligibleAlarmsAsync(db, new FakeRealtimeNotifier(), now);

        Assert.Equal(0, closedCount);
        Assert.Equal(AlarmStatus.RESOLVED, db.Alarms.Single().Status);
    }

    [Fact]
    public async Task CloseEligibleAlarms_RuleWithoutAutoClose_NeverClosesAutomatically()
    {
        using var db = TestDbContextFactory.Create();
        var (_, _, _, device, _) = TestEntityBuilder.SeedBaseGraph(db);
        var rule = TestEntityBuilder.BillJamRule(); // AutoCloseAfterMinutes = null
        db.AlarmRules.Add(rule);

        var deviceEvent = new DeviceEvent { DeviceId = device.Id, EventType = EventType.BILL_JAM, Severity = Severity.CRITICAL, Message = "x", OccurredAt = DateTimeOffset.UtcNow };
        db.DeviceEvents.Add(deviceEvent);

        var now = DateTimeOffset.UtcNow;
        db.Alarms.Add(new Alarm
        {
            DeviceId = device.Id,
            AlarmRuleId = rule.Id,
            DeviceEventId = deviceEvent.Id,
            Code = rule.Code,
            Severity = Severity.CRITICAL,
            Status = AlarmStatus.RESOLVED,
            Message = "Resuelta",
            RaisedAt = now.AddDays(-2),
            ResolvedAt = now.AddDays(-2),
            SlaDueAt = now
        });
        await db.SaveChangesAsync();

        var closedCount = await AlarmAutoCloseWatcherService.CloseEligibleAlarmsAsync(db, new FakeRealtimeNotifier(), now);

        Assert.Equal(0, closedCount);
    }
}
