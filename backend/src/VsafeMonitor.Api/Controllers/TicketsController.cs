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
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly VsafeDbContext _db;
    private readonly ITicketService _ticketService;

    public TicketsController(VsafeDbContext db, ITicketService ticketService)
    {
        _db = db;
        _ticketService = ticketService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<TicketDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TicketDto>>> GetAll([FromQuery] string? status, [FromQuery] Guid? incidentId)
    {
        var query = IncludeAll(_db.Tickets.AsQueryable());

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<TicketStatus>(status, true, out var st))
            query = query.Where(t => t.Status == st);
        if (incidentId.HasValue) query = query.Where(t => t.IncidentId == incidentId);

        var tickets = await query.OrderByDescending(t => t.CreatedAt).Take(500).ToListAsync();
        return Ok(tickets.Select(DtoMappers.ToTicketDto).ToList());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TicketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketDto>> GetById(Guid id)
    {
        var ticket = await IncludeAll(_db.Tickets.AsQueryable()).FirstOrDefaultAsync(t => t.Id == id);
        if (ticket is null) return NotFound();
        return Ok(DtoMappers.ToTicketDto(ticket));
    }

    /// <summary>Crea un ticket formal de atencion ligado a un incidente.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateTicketRequest request)
    {
        var ticketId = await _ticketService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = ticketId }, ticketId);
    }

    [HttpPatch("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Update(Guid id, [FromBody] UpdateTicketRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _ticketService.UpdateAsync(id, request.Diagnosis, request.Activities, performedByUserId));

    [HttpPost("{id:guid}/schedule")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Schedule(Guid id, [FromBody] ScheduleTicketRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _ticketService.ScheduleAsync(id, request.ScheduledDate, performedByUserId));

    [HttpPost("{id:guid}/arrival")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> RecordArrival(Guid id, [FromQuery] Guid performedByUserId) =>
        Guard(() => _ticketService.RecordArrivalAsync(id, performedByUserId));

    [HttpPost("{id:guid}/parts")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> AddPart(Guid id, [FromBody] AddTicketPartRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _ticketService.AddPartAsync(id, request.PartName, request.Quantity, performedByUserId));

    [HttpPost("{id:guid}/evidence")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> AddEvidence(Guid id, [FromBody] AddEvidenceRequest request) =>
        Guard(() => _ticketService.AddEvidenceAsync(id, request.UserId, request.Description, request.Url));

    [HttpPost("{id:guid}/complete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Complete(Guid id, [FromQuery] Guid performedByUserId) =>
        Guard(() => _ticketService.CompleteAsync(id, performedByUserId));

    [HttpPost("{id:guid}/close")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Close(Guid id, [FromBody] CloseIncidentRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _ticketService.CloseAsync(id, request.ResolutionNotes, performedByUserId));

    private static IQueryable<Domain.Entities.Ticket> IncludeAll(IQueryable<Domain.Entities.Ticket> query) => query
        .Include(t => t.AssignedToUser).Include(t => t.CreatedByUser)
        .Include(t => t.Parts)
        .Include(t => t.EvidenceItems).ThenInclude(e => e.UploadedByUser);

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
