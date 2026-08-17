using Microsoft.EntityFrameworkCore;
using Serilog;
using VsafeMonitor.Simulator.Data;
using VsafeMonitor.Simulator.Mqtt;
using VsafeMonitor.Simulator.Workers;

var builder = Host.CreateApplicationBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();
builder.Services.AddSerilog();

builder.Services.Configure<SimulatorOptions>(builder.Configuration.GetSection(SimulatorOptions.SectionName));

var sqlitePath = builder.Configuration["Simulator:SqlitePath"] ?? "simulator-data/simulator.db";
Directory.CreateDirectory(Path.GetDirectoryName(sqlitePath) is { Length: > 0 } dir ? dir : ".");
builder.Services.AddDbContext<SimulatorDbContext>(options => options.UseSqlite($"Data Source={sqlitePath}"));

builder.Services.AddSingleton<MqttConnectionService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<MqttConnectionService>());

builder.Services.AddSingleton<FaultInjectionWorker>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<FaultInjectionWorker>());
builder.Services.AddHostedService<TelemetryWorker>();
builder.Services.AddHostedService<CommandListenerWorker>();
builder.Services.AddHostedService<SimulatorControlListenerService>();

var host = builder.Build();

using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SimulatorDbContext>();
    var options = scope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<SimulatorOptions>>().Value;
    await DeviceRosterInitializer.EnsureSeededAsync(db, options.DeviceCount);
}

host.Run();
