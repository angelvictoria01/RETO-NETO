using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Rules;
using VsafeMonitor.Tests.TestSupport;
using Xunit;

namespace VsafeMonitor.Tests.Integration;

/// <summary>Pruebas de integracion del motor de reglas contra una base de datos InMemory.</summary>
public class AlarmEngineServiceTests
{
    private static AlarmEngineService CreateEngine(VsafeMonitor.Infrastructure.Persistence.VsafeDbContext db, FakeRealtimeNotifier notifier) =>
        new(db, notifier, new RuleConditionEvaluator(), NullLogger<AlarmEngineService>.Instance);

    [Fact]
    public async Task ProcessDeviceEventAsync_MatchingRule_RaisesAlarmAndOpensIncident()
    {
        using var db = TestDbContextFactory.Create();
        var (_, _, _, device, _) = TestEntityBuilder.SeedBaseGraph(db);
        var rule = TestEntityBuilder.BillJamRule();
        db.AlarmRules.Add(rule);
        await db.SaveChangesAsync();

        var notifier = new FakeRealtimeNotifier();
        var engine = CreateEngine(db, notifier);

        await engine.ProcessDeviceEventAsync(device.Id, EventType.BILL_JAM, Severity.CRITICAL, "Atasco de billetes", null, DateTimeOffset.UtcNow);

        var alarm = Assert.Single(db.Alarms);
        Assert.Equal(AlarmStatus.NEW, alarm.Status);
        Assert.Equal(rule.Code, alarm.Code);

        var incident = Assert.Single(db.Incidents);
        Assert.Equal(IncidentStatus.OPEN, incident.Status);
        Assert.Equal(alarm.Id, incident.SourceAlarmId);

        Assert.Contains(alarm.Id, notifier.AlarmRaised);
        Assert.Contains(device.Id, notifier.DeviceUpdates);
    }

    [Fact]
    public async Task ProcessDeviceEventAsync_WithinCooldown_DoesNotRaiseSecondAlarm_Deduplication()
    {
        using var db = TestDbContextFactory.Create();
        var (_, _, _, device, _) = TestEntityBuilder.SeedBaseGraph(db);
        var rule = TestEntityBuilder.BillJamRule(cooldownMinutes: 30);
        db.AlarmRules.Add(rule);
        await db.SaveChangesAsync();

        var engine = CreateEngine(db, new FakeRealtimeNotifier());
        var now = DateTimeOffset.UtcNow;

        await engine.ProcessDeviceEventAsync(device.Id, EventType.BILL_JAM, Severity.CRITICAL, "Atasco 1", null, now);
        await engine.ProcessDeviceEventAsync(device.Id, EventType.BILL_JAM, Severity.CRITICAL, "Atasco 2", null, now.AddMinutes(5));

        // El segundo evento cae dentro del cooldown de 30 min: no debe generar una segunda alarma.
        Assert.Single(db.Alarms);
    }

    [Fact]
    public async Task ProcessDeviceEventAsync_AfterCooldownExpires_RaisesNewAlarm()
    {
        using var db = TestDbContextFactory.Create();
        var (_, _, _, device, _) = TestEntityBuilder.SeedBaseGraph(db);
        var rule = TestEntityBuilder.BillJamRule(cooldownMinutes: 10);
        db.AlarmRules.Add(rule);
        await db.SaveChangesAsync();

        var engine = CreateEngine(db, new FakeRealtimeNotifier());
        var now = DateTimeOffset.UtcNow;

        await engine.ProcessDeviceEventAsync(device.Id, EventType.BILL_JAM, Severity.CRITICAL, "Atasco 1", null, now);
        await engine.ProcessDeviceEventAsync(device.Id, EventType.BILL_JAM, Severity.CRITICAL, "Atasco 2", null, now.AddMinutes(15));

        Assert.Equal(2, db.Alarms.Count());
    }

    [Fact]
    public async Task ProcessDeviceEventAsync_RepetitionRule_RequiresConfiguredOccurrencesBeforeFiring()
    {
        using var db = TestDbContextFactory.Create();
        var (_, _, _, device, _) = TestEntityBuilder.SeedBaseGraph(db);
        var rule = TestEntityBuilder.BillJamRule(repetitionCount: 5, repetitionWindowMinutes: 1440);
        db.AlarmRules.Add(rule);
        await db.SaveChangesAsync();

        var engine = CreateEngine(db, new FakeRealtimeNotifier());
        var now = DateTimeOffset.UtcNow;

        for (int i = 0; i < 4; i++)
        {
            await engine.ProcessDeviceEventAsync(device.Id, EventType.BILL_JAM, Severity.CRITICAL, $"Atasco {i}", null, now.AddMinutes(i));
            Assert.Empty(db.Alarms); // aun no se alcanzan las 5 repeticiones
        }

        await engine.ProcessDeviceEventAsync(device.Id, EventType.BILL_JAM, Severity.CRITICAL, "Atasco 5", null, now.AddMinutes(5));

        Assert.Single(db.Alarms); // la quinta ocurrencia dispara la alarma
    }

    [Fact]
    public async Task ProcessDeviceEventAsync_RepetitionRule_OutsideWindow_DoesNotAccumulate()
    {
        using var db = TestDbContextFactory.Create();
        var (_, _, _, device, _) = TestEntityBuilder.SeedBaseGraph(db);
        var rule = TestEntityBuilder.BillJamRule(repetitionCount: 3, repetitionWindowMinutes: 60);
        db.AlarmRules.Add(rule);
        await db.SaveChangesAsync();

        var engine = CreateEngine(db, new FakeRealtimeNotifier());
        var now = DateTimeOffset.UtcNow;

        await engine.ProcessDeviceEventAsync(device.Id, EventType.BILL_JAM, Severity.CRITICAL, "Atasco 1", null, now);
        await engine.ProcessDeviceEventAsync(device.Id, EventType.BILL_JAM, Severity.CRITICAL, "Atasco 2", null, now.AddMinutes(90)); // fuera de la ventana de 60 min
        await engine.ProcessDeviceEventAsync(device.Id, EventType.BILL_JAM, Severity.CRITICAL, "Atasco 3", null, now.AddMinutes(95));

        // Solo 2 ocurrencias efectivas dentro de cualquier ventana de 60 min: no alcanza el umbral de 3.
        Assert.Empty(db.Alarms);
    }

    [Fact]
    public async Task ProcessDeviceEventAsync_RecoveryEvent_ResolvesAlarmAndIncident()
    {
        using var db = TestDbContextFactory.Create();
        var (_, _, _, device, _) = TestEntityBuilder.SeedBaseGraph(db);
        var rule = TestEntityBuilder.BillJamRule();
        db.AlarmRules.Add(rule);
        await db.SaveChangesAsync();

        var notifier = new FakeRealtimeNotifier();
        var engine = CreateEngine(db, notifier);
        var now = DateTimeOffset.UtcNow;

        await engine.ProcessDeviceEventAsync(device.Id, EventType.BILL_JAM, Severity.CRITICAL, "Atasco", null, now);
        await engine.ProcessDeviceEventAsync(device.Id, EventType.RECOVERY, Severity.NORMAL, "Normalizado", null, now.AddMinutes(2), relatedEventType: EventType.BILL_JAM);

        var alarm = Assert.Single(db.Alarms);
        Assert.Equal(AlarmStatus.RESOLVED, alarm.Status);
        Assert.NotNull(alarm.ResolvedAt);

        var incident = Assert.Single(db.Incidents);
        Assert.Equal(IncidentStatus.RESOLVED, incident.Status);
    }

    [Fact]
    public async Task ProcessDeviceEventAsync_DeviceInMaintenance_SuppressesAlarmVisibility()
    {
        using var db = TestDbContextFactory.Create();
        var (_, _, _, device, _) = TestEntityBuilder.SeedBaseGraph(db);
        device.Status = Domain.Enums.DeviceStatus.MAINTENANCE;
        var rule = TestEntityBuilder.BillJamRule();
        rule.SuppressDuringMaintenance = true;
        db.AlarmRules.Add(rule);
        await db.SaveChangesAsync();

        var engine = CreateEngine(db, new FakeRealtimeNotifier());
        await engine.ProcessDeviceEventAsync(device.Id, EventType.BILL_JAM, Severity.CRITICAL, "Atasco durante mantenimiento", null, DateTimeOffset.UtcNow);

        var alarm = Assert.Single(db.Alarms);
        Assert.Equal(AlarmStatus.MAINTENANCE, alarm.Status);
        Assert.Empty(db.Incidents); // no se crea incidente para alarmas silenciadas por mantenimiento
        Assert.Empty(db.Alerts);
    }
}
