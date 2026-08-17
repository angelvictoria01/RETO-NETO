namespace VsafeMonitor.Infrastructure.Mqtt;

public class MqttOptions
{
    public const string SectionName = "Mqtt";

    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 1883;
    public string ClientId { get; set; } = "vsafe-monitor-api";
    public string? Username { get; set; }
    public string? Password { get; set; }

    /// <summary>Prefijo de topics propio VSAFE. [VALIDAR CON DESARROLLO]</summary>
    public string TopicPrefix { get; set; } = "vsafe/v1";

    /// <summary>Segundos sin heartbeat tras los cuales un equipo se considera OFFLINE.</summary>
    public int OfflineThresholdSeconds { get; set; } = 90;
}
