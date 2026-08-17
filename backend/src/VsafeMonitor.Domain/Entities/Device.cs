using VsafeMonitor.Domain.Common;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Domain.Entities;

public class Device : BaseEntity
{
    public string SerialNumber { get; set; } = default!;
    public string Name { get; set; } = default!;

    public Guid ClientId { get; set; }
    public Client Client { get; set; } = default!;

    public Guid BranchId { get; set; }
    public Branch Branch { get; set; } = default!;

    public Guid DeviceModelId { get; set; }
    public DeviceModel DeviceModel { get; set; } = default!;

    public DeviceStatus Status { get; set; } = DeviceStatus.UNKNOWN;

    /// <summary>Derivado: true si LastHeartbeatAt es mas reciente que el umbral de offline (ver DeviceOnlineOptions).</summary>
    public bool IsOnline { get; set; }

    public int HealthScore { get; set; } = 100;

    public DateTimeOffset? LastHeartbeatAt { get; set; }
    public DateTimeOffset? LastTelemetryAt { get; set; }

    public double? LastCpuPercent { get; set; }
    public double? LastMemoryPercent { get; set; }
    public double? LastDiskPercent { get; set; }

    public string FirmwareVersion { get; set; } = "1.0.0";
    public string SimulatedIpAddress { get; set; } = default!;
    public DateTimeOffset InstalledAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>Fecha limite del proximo mantenimiento preventivo. Si es pasada, la regla "Mantenimiento vencido" dispara.</summary>
    public DateTimeOffset? NextMaintenanceDueAt { get; set; }
    public DateTimeOffset? LastMaintenanceAt { get; set; }

    public ICollection<Component> Components { get; set; } = new List<Component>();
}
