using VsafeMonitor.Domain.Common;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>Solo aplica a Role=CLIENTE: restringe visibilidad a un cliente especifico.</summary>
    public Guid? ClientId { get; set; }
    public Client? Client { get; set; }
}
