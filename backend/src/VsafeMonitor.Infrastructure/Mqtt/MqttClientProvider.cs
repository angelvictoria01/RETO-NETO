using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Extensions.ManagedClient;

namespace VsafeMonitor.Infrastructure.Mqtt;

/// <summary>Cliente MQTT administrado (autoreconexion) compartido por el suscriptor y el publicador de comandos.</summary>
public class MqttClientProvider : IHostedService, IAsyncDisposable
{
    private readonly MqttOptions _options;
    private readonly ILogger<MqttClientProvider> _logger;
    public IManagedMqttClient Client { get; }

    public MqttClientProvider(IOptions<MqttOptions> options, ILogger<MqttClientProvider> logger)
    {
        _options = options.Value;
        _logger = logger;
        Client = new MqttFactory().CreateManagedMqttClient();
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var clientOptionsBuilder = new MqttClientOptionsBuilder()
            .WithClientId($"{_options.ClientId}-{Guid.NewGuid():N}")
            .WithTcpServer(_options.Host, _options.Port)
            .WithCleanSession();

        if (!string.IsNullOrWhiteSpace(_options.Username))
        {
            clientOptionsBuilder = clientOptionsBuilder.WithCredentials(_options.Username, _options.Password);
        }

        var managedOptions = new ManagedMqttClientOptionsBuilder()
            .WithAutoReconnectDelay(TimeSpan.FromSeconds(5))
            .WithClientOptions(clientOptionsBuilder.Build())
            .Build();

        Client.ConnectedAsync += _ =>
        {
            _logger.LogInformation("Conectado al broker MQTT {Host}:{Port}", _options.Host, _options.Port);
            return Task.CompletedTask;
        };
        Client.DisconnectedAsync += args =>
        {
            _logger.LogWarning("Desconectado del broker MQTT: {Reason}", args.Reason);
            return Task.CompletedTask;
        };

        await Client.StartAsync(managedOptions);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await Client.StopAsync();
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await Task.CompletedTask;
    }
}
