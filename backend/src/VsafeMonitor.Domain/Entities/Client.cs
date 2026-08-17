using VsafeMonitor.Domain.Common;

namespace VsafeMonitor.Domain.Entities;

public class Client : BaseEntity
{
    public string Name { get; set; } = default!;
    public string? TaxId { get; set; }
    public string? ContactName { get; set; }
    public string? ContactEmail { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Branch> Branches { get; set; } = new List<Branch>();
}
