using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VsafeMonitor.Application.RealTime;
using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Audit;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Infrastructure.Rules;

/// <summary>
/// Cierra automaticamente alarmas RESOLVED cuya AlarmRule tiene AutoCloseAfterMinutes configurado
/// y ya transcurrio ese tiempo sin intervencion manual (rule: "cierre automatico").
/// </summary>
public class AlarmAutoCloseWatcherService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AlarmAutoCloseWatcherService> _logger;
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(30);

    public AlarmAutoCloseWatcherService(IServiceScopeFactory scopeFactory, ILogger<AlarmAutoCloseWatcherService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en AlarmAutoCloseWatcherService");
            }
        }
    }

    private async Task RunOnceAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VsafeDbContext>();
        var notifier = scope.ServiceProvider.GetRequiredService<IRealtimeNotifier>();
        var closedCount = await CloseEligibleAlarmsAsync(db, notifier, DateTimeOffset.UtcNow, ct);
        if (closedCount > 0) _logger.LogInformation("{Count} alarma(s) cerradas automaticamente", closedCount);
    }

    /// <summary>Nucleo testable: cierra alarmas RESOLVED cuyo AutoCloseAfterMinutes ya se cumplio. Devuelve cuantas se cerraron.</summary>
    public static async Task<int> CloseEligibleAlarmsAsync(VsafeDbContext db, IRealtimeNotifier notifier, DateTimeOffset now, CancellationToken ct = default)
    {
        var candidates = await db.Alarms
            .Include(a => a.AlarmRule)
            .Where(a => a.Status == AlarmStatus.RESOLVED && a.AlarmRule.AutoCloseAfterMinutes != null && a.ResolvedAt != null)
            .ToListAsync(ct);

        var toClose = candidates
            .Where(a => (now - a.ResolvedAt!.Value).TotalMinutes >= a.AlarmRule.AutoCloseAfterMinutes!.Value)
            .ToList();

        foreach (var alarm in toClose)
        {
            db.AlarmStateTransitions.Add(new AlarmStateTransition
            {
                AlarmId = alarm.Id,
                FromStatus = alarm.Status,
                ToStatus = AlarmStatus.CLOSED,
                PerformedByUserId = null,
                Comment = "Cierre automatico"
            });
            alarm.Status = AlarmStatus.CLOSED;
            alarm.ClosedAt = now;
            AuditHelper.Log(db, nameof(Alarm), alarm.Id, "AUTO_CLOSED", null, alarm.CorrelationId, "Cierre automatico");
        }

        if (toClose.Count > 0)
        {
            await db.SaveChangesAsync(ct);
            foreach (var alarm in toClose) await notifier.NotifyAlarmUpdatedAsync(alarm.Id, ct);
        }

        return toClose.Count;
    }
}
