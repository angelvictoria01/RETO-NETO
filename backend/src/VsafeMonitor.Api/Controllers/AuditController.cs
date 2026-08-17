using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Application.Incidents;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/audit")]
public class AuditController : ControllerBase
{
    private readonly VsafeDbContext _db;

    public AuditController(VsafeDbContext db)
    {
        _db = db;
    }

    /// <summary>Linea de tiempo de auditoria filtrable por tipo/entidad o por correlationId.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<TimelineEntryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TimelineEntryDto>>> GetAll(
        [FromQuery] string? entityType, [FromQuery] Guid? entityId, [FromQuery] Guid? correlationId, [FromQuery] int take = 200)
    {
        var query = _db.AuditLogEntries.Include(a => a.PerformedByUser).AsQueryable();

        if (!string.IsNullOrWhiteSpace(entityType)) query = query.Where(a => a.EntityType == entityType);
        if (entityId.HasValue) query = query.Where(a => a.EntityId == entityId);
        if (correlationId.HasValue) query = query.Where(a => a.CorrelationId == correlationId);

        var entries = await query.OrderByDescending(a => a.PerformedAt).Take(Math.Clamp(take, 1, 1000)).ToListAsync();

        return Ok(entries.Select(e => new TimelineEntryDto(
            e.PerformedAt, e.EntityType, e.EntityId, e.Action, e.PerformedByUser?.FullName, e.DetailsJson)).ToList());
    }
}
