using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Api.Mapping;
using VsafeMonitor.Application.Devices;
using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/devices")]
public class DevicesController : ControllerBase
{
    private readonly VsafeDbContext _db;

    public DevicesController(VsafeDbContext db)
    {
        _db = db;
    }

    /// <summary>Lista equipos con filtros opcionales por cliente, sucursal, estado y busqueda de texto.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<DeviceListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DeviceListItemDto>>> GetAll(
        [FromQuery] Guid? clientId, [FromQuery] Guid? branchId, [FromQuery] string? status,
        [FromQuery] bool? isOnline, [FromQuery] string? search)
    {
        var query = _db.Devices
            .Include(d => d.Client).Include(d => d.Branch).Include(d => d.DeviceModel)
            .AsQueryable();

        if (clientId.HasValue) query = query.Where(d => d.ClientId == clientId);
        if (branchId.HasValue) query = query.Where(d => d.BranchId == branchId);
        if (isOnline.HasValue) query = query.Where(d => d.IsOnline == isOnline);
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<DeviceStatus>(status, true, out var st))
            query = query.Where(d => d.Status == st);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(d => d.Name.Contains(search) || d.SerialNumber.Contains(search));

        var devices = await query.OrderBy(d => d.Name).ToListAsync();
        var deviceIds = devices.Select(d => d.Id).ToList();

        var alarmStatuses = await _db.Alarms
            .Where(a => deviceIds.Contains(a.DeviceId))
            .Select(a => new { a.DeviceId, a.Status })
            .ToListAsync();
        var activeAlarmCounts = alarmStatuses
            .Where(a => AlarmStateMachine.IsActive(a.Status))
            .GroupBy(a => a.DeviceId)
            .ToDictionary(g => g.Key, g => g.Count());

        var result = devices.Select(d => DtoMappers.ToListItemDto(d, activeAlarmCounts.GetValueOrDefault(d.Id))).ToList();
        return Ok(result);
    }

    /// <summary>Detalle de un equipo: componentes y telemetria reciente (ultimas 24h).</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DeviceDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeviceDetailDto>> GetById(Guid id)
    {
        var device = await _db.Devices
            .Include(d => d.Client).Include(d => d.Branch).Include(d => d.DeviceModel).Include(d => d.Components)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (device is null) return NotFound();

        var since = DateTimeOffset.UtcNow.AddHours(-24);
        var telemetry = await _db.TelemetrySnapshots
            .Where(t => t.DeviceId == id && t.Timestamp >= since)
            .OrderBy(t => t.Timestamp)
            .ToListAsync();

        var componentDtos = device.Components.OrderBy(c => c.Type).Select(DtoMappers.ToComponentDto).ToList();
        var telemetryDtos = telemetry.Select(DtoMappers.ToTelemetryPointDto).ToList();

        return Ok(DtoMappers.ToDetailDto(device, componentDtos, telemetryDtos));
    }
}
