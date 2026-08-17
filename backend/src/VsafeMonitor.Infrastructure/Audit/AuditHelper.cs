using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Infrastructure.Audit;

/// <summary>Helper para registrar entradas de auditoria dentro del mismo SaveChanges de la operacion de negocio.</summary>
public static class AuditHelper
{
    public static void Log(VsafeDbContext db, string entityType, Guid entityId, string action,
        Guid? performedByUserId, Guid? correlationId, string? details = null)
    {
        db.AuditLogEntries.Add(new AuditLogEntry
        {
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            PerformedByUserId = performedByUserId,
            PerformedAt = DateTimeOffset.UtcNow,
            CorrelationId = correlationId,
            DetailsJson = details
        });
    }
}
