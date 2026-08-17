using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Api.Mapping;
using VsafeMonitor.Application.RemoteActions;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/remote-actions")]
public class RemoteActionsController : ControllerBase
{
    private readonly VsafeDbContext _db;
    private readonly IRemoteActionService _remoteActionService;

    public RemoteActionsController(VsafeDbContext db, IRemoteActionService remoteActionService)
    {
        _db = db;
        _remoteActionService = remoteActionService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<RemoteActionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RemoteActionDto>>> GetAll([FromQuery] Guid? deviceId, [FromQuery] Guid? incidentId)
    {
        var query = _db.RemoteActions.Include(r => r.Device).Include(r => r.RequestedByUser).AsQueryable();
        if (deviceId.HasValue) query = query.Where(r => r.DeviceId == deviceId);
        if (incidentId.HasValue) query = query.Where(r => r.IncidentId == incidentId);

        var actions = await query.OrderByDescending(r => r.RequestedAt).Take(200).ToListAsync();
        return Ok(actions.Select(DtoMappers.ToRemoteActionDto).ToList());
    }

    /// <summary>
    /// Ejecuta un diagnostico remoto u otra accion simulada sobre el equipo (paso: "se ejecuta un
    /// diagnostico remoto simulado"). El comando se publica por MQTT y el simulador responde.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<ActionResult<Guid>> Execute([FromBody] ExecuteRemoteActionRequest request)
    {
        var actionId = await _remoteActionService.ExecuteAsync(request);
        return CreatedAtAction(nameof(GetAll), new { }, actionId);
    }
}
