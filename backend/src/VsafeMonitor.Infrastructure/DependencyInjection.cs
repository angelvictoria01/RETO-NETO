using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VsafeMonitor.Application.Auth;
using VsafeMonitor.Application.Devices;
using VsafeMonitor.Application.Incidents;
using VsafeMonitor.Application.RemoteActions;
using VsafeMonitor.Application.Rules;
using VsafeMonitor.Application.Simulator;
using VsafeMonitor.Infrastructure.Auth;
using VsafeMonitor.Infrastructure.Devices;
using VsafeMonitor.Infrastructure.Incidents;
using VsafeMonitor.Infrastructure.Mqtt;
using VsafeMonitor.Infrastructure.Persistence;
using VsafeMonitor.Infrastructure.RemoteActions;
using VsafeMonitor.Infrastructure.Rules;

namespace VsafeMonitor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<VsafeDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Postgres")));

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<MqttOptions>(configuration.GetSection(MqttOptions.SectionName));

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        services.AddSingleton<IRuleConditionEvaluator, RuleConditionEvaluator>();

        services.AddScoped<IDeviceTelemetryService, DeviceTelemetryService>();
        services.AddScoped<IAlarmEngine, AlarmEngineService>();
        services.AddScoped<IAlarmActionService, AlarmActionService>();
        services.AddScoped<IIncidentService, IncidentService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IRemoteActionService, RemoteActionService>();
        services.AddScoped<ISimulatorControlService, SimulatorControlService>();

        services.AddSingleton<MqttClientProvider>();
        services.AddHostedService(sp => sp.GetRequiredService<MqttClientProvider>());
        services.AddHostedService<MqttSubscriberService>();
        services.AddHostedService<OfflineWatcherService>();
        services.AddHostedService<AlarmAutoCloseWatcherService>();
        services.AddHostedService<MaintenanceDueWatcherService>();

        return services;
    }
}
