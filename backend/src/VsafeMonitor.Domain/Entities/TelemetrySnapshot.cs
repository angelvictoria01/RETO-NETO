using VsafeMonitor.Domain.Common;

namespace VsafeMonitor.Domain.Entities;

/// <summary>Serie de tiempo de metricas del equipo. Independiente de eventos/alarmas.</summary>
public class TelemetrySnapshot : BaseEntity
{
    public Guid DeviceId { get; set; }
    public Device Device { get; set; } = default!;

    public DateTimeOffset Timestamp { get; set; }
    public double CpuPercent { get; set; }
    public double MemoryPercent { get; set; }
    public double DiskPercent { get; set; }

    /// <summary>JSON libre para metricas adicionales (temperatura, vibracion, contadores de casetes, etc).</summary>
    public string? ExtraJson { get; set; }
}
