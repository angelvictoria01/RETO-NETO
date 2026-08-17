using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Api.Mapping;
using VsafeMonitor.Application.Incidents;
using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Audit;
using VsafeMonitor.Infrastructure.Common;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/alarms")]
public class AlarmsController : ControllerBase
{
    private readonly VsafeDbContext _db;
    private readonly IAlarmActionService _alarmActionService;

    public AlarmsController(VsafeDbContext db, IAlarmActionService alarmActionService)
    {
        _db = db;
        _alarmActionService = alarmActionService;
    }

    /// <summary>Lista alarmas con filtros por estado, severidad y equipo (Centro de Alarmas).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<AlarmDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AlarmDto>>> GetAll(
        [FromQuery] string? status, [FromQuery] string? severity, [FromQuery] Guid? deviceId)
    {
        var query = _db.Alarms
            .Include(a => a.Device).ThenInclude(d => d.Client)
            .Include(a => a.Device).ThenInclude(d => d.Branch)
            .Include(a => a.Component)
            .Include(a => a.AssignedToUser)
            .Include(a => a.AcknowledgedByUser)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<AlarmStatus>(status, true, out var st))
            query = query.Where(a => a.Status == st);
        if (!string.IsNullOrWhiteSpace(severity) && Enum.TryParse<Severity>(severity, true, out var sev))
            query = query.Where(a => a.Severity == sev);
        if (deviceId.HasValue) query = query.Where(a => a.DeviceId == deviceId);

        var alarms = await query.OrderByDescending(a => a.RaisedAt).Take(500).ToListAsync();
        return Ok(alarms.Select(DtoMappers.ToAlarmDto).ToList());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AlarmDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlarmDto>> GetById(Guid id)
    {
        var alarm = await LoadAsync(id);
        if (alarm is null) return NotFound();
        return Ok(DtoMappers.ToAlarmDto(alarm));
    }

    /// <summary>Historial de transiciones de estado de la alarma (usuario, fecha, estado anterior/nuevo, comentario, motivo, evidencia).</summary>
    [HttpGet("{id:guid}/transitions")]
    [ProducesResponseType(typeof(List<AlarmTransitionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AlarmTransitionDto>>> GetTransitions(Guid id)
    {
        var transitions = await _db.AlarmStateTransitions
            .Include(t => t.PerformedByUser)
            .Where(t => t.AlarmId == id)
            .OrderBy(t => t.PerformedAt)
            .ToListAsync();
        return Ok(transitions.Select(DtoMappers.ToTransitionDto).ToList());
    }

    /// <summary>Reconoce una alarma (paso: "un monitorista reconoce la alarma").</summary>
    [HttpPost("{id:guid}/acknowledge")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public Task<IActionResult> Acknowledge(Guid id, [FromBody] AcknowledgeAlarmRequest request) =>
        Guard(() => _alarmActionService.AcknowledgeAsync(id, request.UserId, request.Comment));

    /// <summary>Asigna la alarma a un responsable.</summary>
    [HttpPost("{id:guid}/assign")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Assign(Guid id, [FromBody] AssignAlarmRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _alarmActionService.AssignAsync(id, request.AssigneeUserId, performedByUserId, request.Comment));

    /// <summary>Cambia la prioridad de atencion de la alarma.</summary>
    [HttpPost("{id:guid}/priority")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> ChangePriority(Guid id, [FromBody] ChangePriorityRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() =>
        {
            if (!Enum.TryParse<AlarmPriority>(request.Priority, true, out var priority))
                throw new InvalidOperationException($"Prioridad invalida: {request.Priority}");
            return _alarmActionService.ChangePriorityAsync(id, priority, performedByUserId, request.Comment);
        });

    /// <summary>Inicia el diagnostico de la alarma.</summary>
    [HttpPost("{id:guid}/start-diagnosis")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> StartDiagnosis(Guid id, [FromBody] CommentRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _alarmActionService.StartDiagnosisAsync(id, performedByUserId, request.Comment));

    /// <summary>Silencia la alarma por N minutos.</summary>
    [HttpPost("{id:guid}/silence")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Silence(Guid id, [FromBody] SilenceAlarmRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _alarmActionService.SilenceAsync(id, request.Minutes, performedByUserId, request.Reason));

    /// <summary>Marca la alarma como falso positivo.</summary>
    [HttpPost("{id:guid}/false-positive")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> MarkFalsePositive(Guid id, [FromBody] ReasonRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _alarmActionService.MarkFalsePositiveAsync(id, performedByUserId, request.Reason));

    /// <summary>Marca la alarma como duplicada de otra.</summary>
    [HttpPost("{id:guid}/duplicate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> MarkDuplicate(Guid id, [FromBody] MarkDuplicateRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _alarmActionService.MarkDuplicateAsync(id, request.DuplicateOfAlarmId, performedByUserId, request.Reason));

    /// <summary>Resuelve la alarma manualmente.</summary>
    [HttpPost("{id:guid}/resolve")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Resolve(Guid id, [FromBody] CommentRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _alarmActionService.ResolveAsync(id, performedByUserId, request.Comment));

    /// <summary>Cierra la alarma.</summary>
    [HttpPost("{id:guid}/close")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Close(Guid id, [FromBody] CommentRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _alarmActionService.CloseAsync(id, performedByUserId, request.Comment));

    /// <summary>Reabre una alarma cerrada/resuelta/falso positivo.</summary>
    [HttpPost("{id:guid}/reopen")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Reopen(Guid id, [FromBody] ReasonRequest request, [FromQuery] Guid performedByUserId) =>
        Guard(() => _alarmActionService.ReopenAsync(id, performedByUserId, request.Reason));

    /// <summary>Crea un incidente a partir de la alarma si aun no tiene uno (accion manual desde el Centro de Alarmas).</summary>
    [HttpPost("{id:guid}/create-incident")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<ActionResult<Guid>> CreateIncident(Guid id, [FromQuery] Guid performedByUserId)
    {
        try
        {
            var incidentId = await EnsureIncidentForAlarmAsync(id, performedByUserId);
            return Ok(incidentId);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private async Task<Guid> EnsureIncidentForAlarmAsync(Guid alarmId, Guid performedByUserId)
    {
        var existingLink = await _db.IncidentAlarms.FirstOrDefaultAsync(ia => ia.AlarmId == alarmId);
        if (existingLink is not null) return existingLink.IncidentId;

        var alarm = await _db.Alarms.Include(a => a.Device).Include(a => a.AlarmRule)
            .FirstOrDefaultAsync(a => a.Id == alarmId)
            ?? throw new InvalidOperationException($"Alarma {alarmId} no encontrada");

        var incident = new Incident
        {
            FolioNumber = FolioGenerator.Generate("INC", DateTimeOffset.UtcNow),
            Title = $"{alarm.AlarmRule.Name} - {alarm.Device.Name}",
            Description = alarm.Message,
            SourceAlarmId = alarm.Id,
            DeviceId = alarm.DeviceId,
            ClientId = alarm.Device.ClientId,
            BranchId = alarm.Device.BranchId,
            Severity = alarm.Severity,
            Priority = alarm.Priority,
            Status = IncidentStatus.OPEN,
            OpenedAt = DateTimeOffset.UtcNow,
            SlaTargetMinutes = alarm.AlarmRule.SlaTargetMinutes,
            SlaDueAt = alarm.SlaDueAt,
            CorrelationId = alarm.CorrelationId
        };
        _db.Incidents.Add(incident);
        _db.IncidentAlarms.Add(new IncidentAlarm { Incident = incident, Alarm = alarm });
        AuditHelper.Log(_db, nameof(Incident), incident.Id, "OPENED_MANUALLY", performedByUserId, incident.CorrelationId, alarm.Message);
        await _db.SaveChangesAsync();
        return incident.Id;
    }

    private async Task<Alarm?> LoadAsync(Guid id) =>
        await _db.Alarms
            .Include(a => a.Device).ThenInclude(d => d.Client)
            .Include(a => a.Device).ThenInclude(d => d.Branch)
            .Include(a => a.Component)
            .Include(a => a.AssignedToUser)
            .Include(a => a.AcknowledgedByUser)
            .FirstOrDefaultAsync(a => a.Id == id);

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
