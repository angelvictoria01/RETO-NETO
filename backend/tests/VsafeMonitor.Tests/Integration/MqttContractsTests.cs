using System.Text.Json;
using VsafeMonitor.Infrastructure.Mqtt;
using Xunit;

namespace VsafeMonitor.Tests.Integration;

/// <summary>
/// Verifica el contrato de mensajes MQTT usado por la ingesta (MqttSubscriberService): que los
/// payloads JSON que el simulador envia se deserializan correctamente al tipo esperado.
/// </summary>
public class MqttContractsTests
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    [Fact]
    public void HeartbeatMessage_RoundTripsThroughJson()
    {
        var original = new HeartbeatMessage("VSF-0001", DateTimeOffset.UtcNow, "1.2.3");
        var json = JsonSerializer.Serialize(original, Options);
        var deserialized = JsonSerializer.Deserialize<HeartbeatMessage>(json, Options);

        Assert.NotNull(deserialized);
        Assert.Equal(original.DeviceSerial, deserialized!.DeviceSerial);
        Assert.Equal(original.FirmwareVersion, deserialized.FirmwareVersion);
    }

    [Fact]
    public void TelemetryMessage_RoundTripsWithComponents()
    {
        var original = new TelemetryMessage(
            "VSF-0002", DateTimeOffset.UtcNow, 45.5, 60.1, 30.0,
            new List<TelemetryComponentReading> { new("PRINTER", "Impresora", "NORMAL", "OK") });

        var json = JsonSerializer.Serialize(original, Options);
        var deserialized = JsonSerializer.Deserialize<TelemetryMessage>(json, Options);

        Assert.NotNull(deserialized);
        Assert.Equal(45.5, deserialized!.CpuPercent);
        Assert.Single(deserialized.Components!);
        Assert.Equal("PRINTER", deserialized.Components![0].Type);
    }

    [Fact]
    public void DeviceEventMessage_RoundTripsWithRelatedEventType()
    {
        var original = new DeviceEventMessage("VSF-0003", DateTimeOffset.UtcNow, "RECOVERY", "NORMAL", "Normalizado", "BILL_JAM");

        var json = JsonSerializer.Serialize(original, Options);
        var deserialized = JsonSerializer.Deserialize<DeviceEventMessage>(json, Options);

        Assert.NotNull(deserialized);
        Assert.Equal("BILL_JAM", deserialized!.RelatedEventType);
    }

    [Fact]
    public void DeviceEventMessage_RelatedEventTypeDefaultsToNull_WhenAbsentFromPayload()
    {
        // Simula un payload publicado por el simulador ANTES de que existiera relatedEventType,
        // para asegurar compatibilidad hacia atras del contrato.
        var legacyJson = "{\"deviceSerial\":\"VSF-0004\",\"timestamp\":\"2026-01-01T00:00:00Z\",\"eventType\":\"BILL_JAM\",\"severity\":\"CRITICAL\",\"message\":\"Atasco\"}";

        var deserialized = JsonSerializer.Deserialize<DeviceEventMessage>(legacyJson, Options);

        Assert.NotNull(deserialized);
        Assert.Null(deserialized!.RelatedEventType);
    }

    [Fact]
    public void SimulateScenarioCommand_RoundTrips()
    {
        var original = new SimulateScenarioCommand("ACTIVATE", "BILL_JAM", "CRITICAL", 90);
        var json = JsonSerializer.Serialize(original, Options);
        var deserialized = JsonSerializer.Deserialize<SimulateScenarioCommand>(json, Options);

        Assert.NotNull(deserialized);
        Assert.Equal("ACTIVATE", deserialized!.Action);
        Assert.Equal(90, deserialized.DurationSeconds);
    }

    [Theory]
    [InlineData("vsafe/v1", "VSF-0001", "vsafe/v1/VSF-0001/heartbeat")]
    public void MqttTopics_Heartbeat_BuildsExpectedTopic(string prefix, string serial, string expected)
    {
        Assert.Equal(expected, MqttTopics.Heartbeat(prefix, serial));
    }

    [Fact]
    public void MqttTopics_Wildcards_MatchSingleDeviceTopics()
    {
        const string prefix = "vsafe/v1";
        const string serial = "VSF-0007";

        AssertMatchesWildcard(MqttTopics.HeartbeatWildcard(prefix), MqttTopics.Heartbeat(prefix, serial));
        AssertMatchesWildcard(MqttTopics.TelemetryWildcard(prefix), MqttTopics.Telemetry(prefix, serial));
        AssertMatchesWildcard(MqttTopics.EventWildcard(prefix), MqttTopics.Event(prefix, serial));
        AssertMatchesWildcard(MqttTopics.SimulateWildcard(prefix), MqttTopics.Simulate(prefix, serial));
    }

    private static void AssertMatchesWildcard(string wildcardTopic, string concreteTopic)
    {
        // Traduce el comodin MQTT "+" (un solo nivel) a una expresion regular simple para la prueba.
        var pattern = "^" + string.Join("/", wildcardTopic.Split('/').Select(seg => seg == "+" ? "[^/]+" : System.Text.RegularExpressions.Regex.Escape(seg))) + "$";
        Assert.Matches(pattern, concreteTopic);
    }
}
