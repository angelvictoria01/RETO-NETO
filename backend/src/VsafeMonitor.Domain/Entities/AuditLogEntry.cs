using VsafeMonitor.Domain.Common;

namespace VsafeMonitor.Domain.Entities;

/// <summary>Registro inmutable de auditoria para reconstruir la linea de tiempo de cualquier entidad.</summary>
public class AuditLogEntry : BaseEntity
{
    public string EntityType { get; set; } = default!;
    public Guid EntityId { get; set; }
    public string Action { get; set; } = default!;

    public Guid? PerformedByUserId { get; set; }
    public User? PerformedByUser { get; set; }

    public DateTimeOffset PerformedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>JSON libre con detalles del cambio (valores previos/nuevos).</summary>
    public string? DetailsJson { get; set; }

    public Guid? CorrelationId { get; set; }
}
