using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VsafeMonitor.Application.Devices;

namespace VsafeMonitor.Infrastructure.Devices;

/// <summary>Escanea periodicamente equipos sin heartbeat reciente y los marca OFFLINE.</summary>
public class OfflineWatcherService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OfflineWatcherService> _logger;
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(20);

    public OfflineWatcherService(IServiceScopeFactory scopeFactory, ILogger<OfflineWatcherService> logger)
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
                using var scope = _scopeFactory.CreateScope();
                var svc = scope.ServiceProvider.GetRequiredService<IDeviceTelemetryService>();
                var count = await svc.DetectOfflineDevicesAsync(stoppingToken);
                if (count > 0) _logger.LogInformation("{Count} equipo(s) marcados OFFLINE por falta de heartbeat", count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en OfflineWatcherService");
            }
        }
    }
}
