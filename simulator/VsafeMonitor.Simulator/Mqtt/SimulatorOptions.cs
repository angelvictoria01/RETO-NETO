namespace VsafeMonitor.Simulator.Mqtt;

public class SimulatorOptions
{
    public const string SectionName = "Simulator";

    public string MqttHost { get; set; } = "localhost";
    public int MqttPort { get; set; } = 1883;
    public string TopicPrefix { get; set; } = "vsafe/v1";
    public int DeviceCount { get; set; } = 30;

    public int TelemetryIntervalSeconds { get; set; } = 15;
    public int FaultInjectionIntervalSeconds { get; set; } = 60;
    public int FaultAutoRecoverSeconds { get; set; } = 45;

    /// <summary>Probabilidad (0-1) de que el ciclo de inyeccion de fallas realmente genere una falla.</summary>
    public double FaultInjectionProbability { get; set; } = 0.6;
}
