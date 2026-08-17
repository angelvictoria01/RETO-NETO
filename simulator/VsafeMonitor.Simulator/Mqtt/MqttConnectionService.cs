using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Extensions.ManagedClient;

namespace VsafeMonitor.Simulator.Mqtt;

/// <summary>Cliente MQTT administrado (autoreconexion) compartido por todos los workers del simulador.</summary>
public class MqttConnectionService : IHostedService
{
    private readonly SimulatorOptions _options;
    private readonly ILogger<MqttConnectionService> _logger;
    public IManagedMqttClient Client { get; }

    public MqttConnectionService(IOptions<SimulatorOptions> options, ILogger<MqttConnectionService> logger)
    {
        _options = options.Value;
        _logger = logger;
        Client = new MqttFactory().CreateManagedMqttClient();
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var clientOptions = new MqttClientOptionsBuilder()
            .WithClientId($"vsafe-simulator-{Guid.NewGuid():N}")
            .WithTcpServer(_options.MqttHost, _options.MqttPort)
            .WithCleanSession()
            .Build();

        var managedOptions = new ManagedMqttClientOptionsBuilder()
            .WithAutoReconnectDelay(TimeSpan.FromSeconds(5))
            .WithClientOptions(clientOptions)
            .Build();

        Client.ConnectedAsync += _ =>
        {
            _logger.LogInformation("Simulador conectado al broker MQTT {Host}:{Port}", _options.MqttHost, _options.MqttPort);
            return Task.CompletedTask;
        };
        Client.DisconnectedAsync += args =>
        {
            _logger.LogWarning("Simulador desconectado del broker MQTT: {Reason}", args.Reason);
            return Task.CompletedTask;
        };

        await Client.StartAsync(managedOptions);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await Client.StopAsync();
    }
}
