using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Api.Mapping;
using VsafeMonitor.Application.Incidents;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/incidents")]
public class IncidentsController : ControllerBase
{
    private readonly VsafeDbContext _db;
    private readonly IIncidentService _incidentService;

    public IncidentsController(VsafeDbContext db, IIncidentService incidentService)
    {
        _db = db;
        _incidentService = incidentService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<IncidentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<IncidentDto>>> GetAll([FromQuery] string? status, [FromQuery] Guid? deviceId)
    {
        var query = IncludeAll(_db.Incidents.AsQueryable());

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<IncidentStatus>(status, true, out var st))
            query = query.Where(i => i.Status == st);
        if (deviceId.HasValue) query = query.Where(i => i.DeviceId == deviceId);

        var incidents = await query.OrderByDescending(i => i.OpenedAt).Take(500).ToListAsync();
        return Ok(incidents.Select(DtoMappers.ToIncidentDto).ToList());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(IncidentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IncidentDto>> GetById(Guid id)
    {
        var incident = await IncludeAll(_db.Incidents.AsQueryable()).FirstOrDefaultAsync(i => i.Id == id);
        if (incident is null) return NotFound();
        return Ok(DtoMappers.ToIncidentDto(incident));
    }

    /// <summary>Asigna un responsable al incidente (paso: "se asigna un responsable").</summary>
    [HttpPost("{id:guid}/assign")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Assign(Guid id, [FromBody] AssignIncidentRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _incidentService.AssignAsync(id, request.AssignedToUserId, performedByUserId, request.Comment));

    /// <summary>Actualiza diagnostico, causa raiz, solucion, grupo de soporte y/o prioridad.</summary>
    [HttpPatch("{id:guid}/details")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> UpdateDetails(Guid id, [FromBody] UpdateIncidentDetailsRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() =>
        {
            AlarmPriority? priority = null;
            if (!string.IsNullOrWhiteSpace(request.Priority) && Enum.TryParse<AlarmPriority>(request.Priority, true, out var p))
                priority = p;
            return _incidentService.UpdateDetailsAsync(id, request.Diagnosis, request.RootCause, request.Solution, request.SupportGroup, priority, performedByUserId);
        });

    [HttpPost("{id:guid}/comments")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> AddComment(Guid id, [FromBody] AddCommentRequest request) =>
        Guard(() => _incidentService.AddCommentAsync(id, request.UserId, request.Comment));

    [HttpPost("{id:guid}/evidence")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> AddEvidence(Guid id, [FromBody] AddEvidenceRequest request) =>
        Guard(() => _incidentService.AddEvidenceAsync(id, request.UserId, request.Description, request.Url));

    /// <summary>Pausa el SLA (espera de cliente, falta de acceso, refaccion, mantenimiento programado).</summary>
    [HttpPost("{id:guid}/sla-pause")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<ActionResult<Guid>> StartSlaPause(Guid id, [FromBody] StartSlaPauseRequest request)
    {
        if (!Enum.TryParse<SlaPauseReason>(request.Reason, true, out var reason))
            return BadRequest(new { message = $"Motivo de pausa invalido: {request.Reason}" });
        try
        {
            var pauseId = await _incidentService.StartSlaPauseAsync(id, reason, request.Comment, request.UserId);
            return Ok(pauseId);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id:guid}/sla-pause/{pauseId:guid}/end")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> EndSlaPause(Guid id, Guid pauseId, [FromQuery] Guid userId) =>
        Guard(() => _incidentService.EndSlaPauseAsync(id, pauseId, userId));

    [HttpPost("{id:guid}/resolve")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Resolve(Guid id, [FromQuery] Guid performedByUserId) =>
        Guard(() => _incidentService.ResolveAsync(id, performedByUserId));

    /// <summary>Cierra el incidente y calcula tiempo de atencion / cumplimiento de SLA.</summary>
    [HttpPost("{id:guid}/close")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Close(Guid id, [FromBody] CloseIncidentRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _incidentService.CloseAsync(id, request.ResolutionNotes, performedByUserId));

    [HttpPost("{id:guid}/reopen")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Reopen(Guid id, [FromBody] ReopenIncidentRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _incidentService.ReopenAsync(id, performedByUserId, request.Reason));

    /// <summary>Linea de tiempo/auditoria de un incidente (evento -> alarma -> ... -> cierre).</summary>
    [HttpGet("{id:guid}/timeline")]
    [ProducesResponseType(typeof(List<TimelineEntryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TimelineEntryDto>>> GetTimeline(Guid id)
    {
        var incident = await _db.Incidents.FirstOrDefaultAsync(i => i.Id == id);
        if (incident is null) return NotFound();

        var entries = await _db.AuditLogEntries
            .Include(a => a.PerformedByUser)
            .Where(a => a.CorrelationId == incident.CorrelationId)
            .OrderBy(a => a.PerformedAt)
            .ToListAsync();

        return Ok(entries.Select(e => new TimelineEntryDto(
            e.PerformedAt, e.EntityType, e.EntityId, e.Action, e.PerformedByUser?.FullName, e.DetailsJson)).ToList());
    }

    private static IQueryable<Domain.Entities.Incident> IncludeAll(IQueryable<Domain.Entities.Incident> query) => query
        .Include(i => i.Device).Include(i => i.Client).Include(i => i.Branch)
        .Include(i => i.AssignedToUser).Include(i => i.IncidentAlarms)
        .Include(i => i.Comments).ThenInclude(c => c.User)
        .Include(i => i.EvidenceItems).ThenInclude(e => e.UploadedByUser)
        .Include(i => i.SlaPauses).ThenInclude(p => p.StartedByUser)
        .Include(i => i.SlaPauses).ThenInclude(p => p.EndedByUser);

    private static async Task<IActionResult> Guard(Func<Task> action)
    {
        try
        {
            await action();
            return new NoContentResult();
        }
        catch (InvalidOperationException ex)
        {
            return new BadRequestObjectResult(new { message = ex.Message });
        }
    }
}
