using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Infrastructure.Rules;

/// <summary>Detecta equipos con mantenimiento preventivo vencido (regla 14: "Mantenimiento vencido").</summary>
public class MaintenanceDueWatcherService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<MaintenanceDueWatcherService> _logger;
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(2);

    public MaintenanceDueWatcherService(IServiceScopeFactory scopeFactory, ILogger<MaintenanceDueWatcherService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        do
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en MaintenanceDueWatcherService");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RunOnceAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VsafeDbContext>();
        var engine = scope.ServiceProvider.GetRequiredService<Application.Rules.IAlarmEngine>();

        var now = DateTimeOffset.UtcNow;
        var overdueDevices = await db.Devices
            .Where(d => d.NextMaintenanceDueAt != null && d.NextMaintenanceDueAt < now && d.Status != DeviceStatus.RETIRED)
            .ToListAsync(ct);

        foreach (var device in overdueDevices)
        {
            var daysOverdue = (now - device.NextMaintenanceDueAt!.Value).TotalDays;
            await engine.ProcessDeviceEventAsync(
                device.Id, EventType.MAINTENANCE_OVERDUE, Severity.WARNING,
                $"Mantenimiento preventivo vencido hace {daysOverdue:F0} dia(s)", null, now, ct: ct);
        }

        if (overdueDevices.Count > 0)
            _logger.LogInformation("{Count} equipo(s) con mantenimiento vencido evaluados", overdueDevices.Count);
    }
}
