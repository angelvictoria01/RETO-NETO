using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using MQTTnet;
using VsafeMonitor.Simulator.Mqtt;

namespace VsafeMonitor.Simulator.Workers;

/// <summary>
/// Escucha comandos del panel de control (vsafe/v1/{serial}/simulate) para activar o normalizar
/// manualmente un escenario de falla, independientemente del ciclo automatico de FaultInjectionWorker.
/// </summary>
public class SimulatorControlListenerService : BackgroundService
{
    private readonly MqttConnectionService _mqtt;
    private readonly FaultInjectionWorker _faultInjectionWorker;
    private readonly SimulatorOptions _options;
    private readonly ILogger<SimulatorControlListenerService> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public SimulatorControlListenerService(
        MqttConnectionService mqtt,
        FaultInjectionWorker faultInjectionWorker,
        IOptions<SimulatorOptions> options,
        ILogger<SimulatorControlListenerService> logger)
    {
        _mqtt = mqtt;
        _faultInjectionWorker = faultInjectionWorker;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _mqtt.Client.SubscribeAsync(new[]
        {
            new MqttTopicFilterBuilder().WithTopic(MqttTopics.SimulateWildcard(_options.TopicPrefix)).Build()
        });

        _mqtt.Client.ApplicationMessageReceivedAsync += async e =>
        {
            var topic = e.ApplicationMessage.Topic;
            var segments = topic.Split('/');
            if (segments.Length < 4 || segments[3] != "simulate") return;
            var serial = segments[2];

            try
            {
                var json = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment.ToArray());
                var command = JsonSerializer.Deserialize<SimulateScenarioCommand>(json, JsonOptions);
                if (command is null) return;

                _logger.LogInformation("Comando de panel de control recibido: {Serial} -> {Action} {EventType}", serial, command.Action, command.EventType);

                if (string.Equals(command.Action, "ACTIVATE", StringComparison.OrdinalIgnoreCase))
                {
                    await _faultInjectionWorker.ActivateManualScenarioAsync(
                        serial, command.EventType, command.Severity ?? "WARNING", command.DurationSeconds ?? 60, stoppingToken);
                }
                else if (string.Equals(command.Action, "NORMALIZE", StringComparison.OrdinalIgnoreCase))
                {
                    await _faultInjectionWorker.ForceRecoveryAsync(serial, stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error procesando comando de simulacion para {Serial}", serial);
            }
        };

        await Task.Delay(Timeout.Infinite, stoppingToken).ContinueWith(_ => { }, TaskScheduler.Default);
    }
}
