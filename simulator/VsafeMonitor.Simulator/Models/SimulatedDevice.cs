namespace VsafeMonitor.Simulator.Models;

/// <summary>Estado local (SQLite) del equipo simulado. Persiste entre reinicios del agente.</summary>
public class SimulatedDevice
{
    public string SerialNumber { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Category { get; set; } = default!;

    public double BaselineCpu { get; set; }
    public double BaselineMemory { get; set; }
    public double BaselineDisk { get; set; }

    /// <summary>EventType (enum del backend, como string) de la falla actualmente activa, o null si esta sano.</summary>
    public string? ActiveFaultEventType { get; set; }
    public DateTimeOffset? FaultInjectedAt { get; set; }

    public DateTimeOffset? LastPublishedAt { get; set; }
}
