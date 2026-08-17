using VsafeMonitor.Domain.Common;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Domain.Entities;

public class Component : BaseEntity
{
    public Guid DeviceId { get; set; }
    public Device Device { get; set; } = default!;

    public ComponentType Type { get; set; }
    public string Name { get; set; } = default!;
    public ComponentStatus Status { get; set; } = ComponentStatus.NORMAL;

    /// <summary>Ultimo valor reportado (texto libre: "78%", "OK", "ATASCADO"). Uso demo/inspeccion.</summary>
    public string? LastValue { get; set; }

    public DateTimeOffset? LastUpdatedAt { get; set; }
}
