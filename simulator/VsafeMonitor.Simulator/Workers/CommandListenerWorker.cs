using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using MQTTnet;
using VsafeMonitor.Simulator.Mqtt;

namespace VsafeMonitor.Simulator.Workers;

/// <summary>
/// Escucha comandos remotos simulados (vsafe/v1/{serial}/command), simula el tiempo de
/// ejecucion y responde por vsafe/v1/{serial}/command/result. Si el equipo tiene una falla
/// activa y la accion es de remediacion (no de solo diagnostico), la normaliza (pasos 13-15
/// del flujo de demo). [VALIDAR CON DESARROLLO] protocolo/comandos propios, no hardware real.
/// </summary>
public class CommandListenerWorker : BackgroundService
{
    // REMOTE_DIAGNOSTIC y PING son de solo lectura: no deben normalizar la falla activa.
    private static readonly HashSet<string> RemediationActionTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "RESTART_SERVICE", "RESTART_APPLICATION", "REBOOT_DEVICE", "CLEAR_JAM", "UNLOCK_DOOR_REMOTE"
    };

    private readonly MqttConnectionService _mqtt;
    private readonly FaultInjectionWorker _faultInjectionWorker;
    private readonly SimulatorOptions _options;
    private readonly ILogger<CommandListenerWorker> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public CommandListenerWorker(
        MqttConnectionService mqtt,
        FaultInjectionWorker faultInjectionWorker,
        IOptions<SimulatorOptions> options,
        ILogger<CommandListenerWorker> logger)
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
            new MqttTopicFilterBuilder().WithTopic(MqttTopics.CommandWildcard(_options.TopicPrefix)).Build()
        });

        _mqtt.Client.ApplicationMessageReceivedAsync += async e =>
        {
            var topic = e.ApplicationMessage.Topic;
            var segments = topic.Split('/');
            if (segments.Length < 4 || segments[3] != "command") return;
            var serial = segments[2];

            try
            {
                var json = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment.ToArray());
                var command = JsonSerializer.Deserialize<CommandMessage>(json, JsonOptions);
                if (command is null) return;

                _logger.LogInformation("Comando recibido: {Serial} -> {Action}", serial, command.ActionType);

                await Task.Delay(TimeSpan.FromSeconds(Random.Shared.Next(2, 5)), stoppingToken);

                if (RemediationActionTypes.Contains(command.ActionType))
                    await _faultInjectionWorker.ForceRecoveryAsync(serial, stoppingToken);

                var result = new CommandResultMessage(
                    command.CommandId, serial, "COMPLETED",
                    $"Accion {command.ActionType} ejecutada correctamente (simulada).",
                    DateTimeOffset.UtcNow);

                var resultJson = JsonSerializer.Serialize(result, JsonOptions);
                var resultMessage = new MqttApplicationMessageBuilder()
                    .WithTopic(MqttTopics.CommandResult(_options.TopicPrefix, serial))
                    .WithPayload(resultJson)
                    .Build();
                await _mqtt.Client.EnqueueAsync(resultMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error procesando comando para {Serial}", serial);
            }
        };

        await Task.Delay(Timeout.Infinite, stoppingToken).ContinueWith(_ => { }, TaskScheduler.Default);
    }
}
