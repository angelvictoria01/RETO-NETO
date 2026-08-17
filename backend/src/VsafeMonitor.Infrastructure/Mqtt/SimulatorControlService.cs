using System.Text.Json;
using Microsoft.Extensions.Options;
using MQTTnet;
using VsafeMonitor.Application.Simulator;

namespace VsafeMonitor.Infrastructure.Mqtt;

public class SimulatorControlService : ISimulatorControlService
{
    private readonly MqttClientProvider _mqtt;
    private readonly MqttOptions _options;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public SimulatorControlService(MqttClientProvider mqtt, IOptions<MqttOptions> options)
    {
        _mqtt = mqtt;
        _options = options.Value;
    }

    public async Task ActivateScenarioAsync(string deviceSerial, string eventType, string severity, int durationSeconds, CancellationToken ct = default)
    {
        var command = new SimulateScenarioCommand("ACTIVATE", eventType, severity, durationSeconds);
        await PublishAsync(deviceSerial, command, ct);
    }

    public async Task NormalizeScenarioAsync(string deviceSerial, string eventType, CancellationToken ct = default)
    {
        var command = new SimulateScenarioCommand("NORMALIZE", eventType, null, null);
        await PublishAsync(deviceSerial, command, ct);
    }

    private async Task PublishAsync(string deviceSerial, SimulateScenarioCommand command, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(command, JsonOptions);
        var message = new MqttApplicationMessageBuilder()
            .WithTopic(MqttTopics.Simulate(_options.TopicPrefix, deviceSerial))
            .WithPayload(json)
            .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce)
            .Build();
        await _mqtt.Client.EnqueueAsync(message);
        await Task.CompletedTask;
        _ = ct;
    }
}
