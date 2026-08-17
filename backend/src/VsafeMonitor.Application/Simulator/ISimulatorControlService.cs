namespace VsafeMonitor.Application.Simulator;

/// <summary>
/// Puerto de salida hacia el panel de control del simulador: activa o normaliza manualmente un
/// escenario de falla en un equipo especifico via MQTT. [VALIDAR CON DESARROLLO]
/// </summary>
public interface ISimulatorControlService
{
    Task ActivateScenarioAsync(string deviceSerial, string eventType, string severity, int durationSeconds, CancellationToken ct = default);
    Task NormalizeScenarioAsync(string deviceSerial, string eventType, CancellationToken ct = default);
}
