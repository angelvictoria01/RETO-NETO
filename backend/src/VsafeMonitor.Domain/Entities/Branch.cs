using VsafeMonitor.Domain.Common;

namespace VsafeMonitor.Domain.Entities;

public class Branch : BaseEntity
{
    public Guid ClientId { get; set; }
    public Client Client { get; set; } = default!;

    public string Name { get; set; } = default!;
    public string? Address { get; set; }
    public string City { get; set; } = default!;
    public string State { get; set; } = default!;
    public string TimeZone { get; set; } = "America/Mexico_City";

    /// <summary>Hora local (0-23) de apertura/cierre para reglas como boveda abierta fuera de horario.</summary>
    public int OperatingHourStart { get; set; } = 7;
    public int OperatingHourEnd { get; set; } = 22;

    public ICollection<Device> Devices { get; set; } = new List<Device>();
}
