using VsafeMonitor.Domain.Common;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Domain.Entities;

/// <summary>
/// Modelo comercial VSAFE (ej. "VSAFE Cash 200"). Capacidades genericas y configurables,
/// no representan especificaciones reales de hardware. [VALIDAR CON DESARROLLO]
/// </summary>
public class DeviceModel : BaseEntity
{
    public string Name { get; set; } = default!;
    public DeviceCategory Category { get; set; }
    public string Manufacturer { get; set; } = "VSAFE";
    public string? Description { get; set; }

    public ICollection<Device> Devices { get; set; } = new List<Device>();
}
