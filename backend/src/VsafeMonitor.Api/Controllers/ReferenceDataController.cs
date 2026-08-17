using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Application.Common;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Api.Controllers;

/// <summary>Catalogos de referencia: clientes, sucursales, modelos de equipo y usuarios.</summary>
[ApiController]
[Authorize]
[Route("api")]
public class ReferenceDataController : ControllerBase
{
    private readonly VsafeDbContext _db;

    public ReferenceDataController(VsafeDbContext db)
    {
        _db = db;
    }

    [HttpGet("clients")]
    [ProducesResponseType(typeof(List<ClientDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ClientDto>>> GetClients()
    {
        var clients = await _db.Clients
            .OrderBy(c => c.Name)
            .Select(c => new ClientDto(c.Id, c.Name, c.TaxId, c.ContactName, c.ContactEmail, c.IsActive,
                c.Branches.Count, _db.Devices.Count(d => d.ClientId == c.Id)))
            .ToListAsync();
        return Ok(clients);
    }

    [HttpGet("branches")]
    [ProducesResponseType(typeof(List<BranchDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BranchDto>>> GetBranches([FromQuery] Guid? clientId)
    {
        var query = _db.Branches.Include(b => b.Client).AsQueryable();
        if (clientId.HasValue) query = query.Where(b => b.ClientId == clientId);

        var branches = await query
            .OrderBy(b => b.Name)
            .Select(b => new BranchDto(b.Id, b.ClientId, b.Client.Name, b.Name, b.City, b.State,
                _db.Devices.Count(d => d.BranchId == b.Id)))
            .ToListAsync();
        return Ok(branches);
    }

    [HttpGet("device-models")]
    [ProducesResponseType(typeof(List<DeviceModelDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DeviceModelDto>>> GetDeviceModels()
    {
        var models = await _db.DeviceModels
            .OrderBy(m => m.Name)
            .Select(m => new DeviceModelDto(m.Id, m.Name, m.Category.ToString(), m.Description,
                _db.Devices.Count(d => d.DeviceModelId == m.Id)))
            .ToListAsync();
        return Ok(models);
    }

    [HttpGet("users")]
    [ProducesResponseType(typeof(List<UserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<UserDto>>> GetUsers([FromQuery] string? role)
    {
        var query = _db.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(role) && Enum.TryParse<Domain.Enums.UserRole>(role, true, out var r))
            query = query.Where(u => u.Role == r);

        var users = await query
            .OrderBy(u => u.FullName)
            .Select(u => new UserDto(u.Id, u.Email, u.FullName, u.Role.ToString(), u.IsActive, u.ClientId))
            .ToListAsync();
        return Ok(users);
    }

    [HttpGet("alarm-rules")]
    [ProducesResponseType(typeof(List<Application.Rules.AlarmRuleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<Application.Rules.AlarmRuleDto>>> GetAlarmRules()
    {
        var rules = await _db.AlarmRules.OrderBy(r => r.Code).ToListAsync();
        return Ok(rules.Select(Mapping.DtoMappers.ToAlarmRuleDto).ToList());
    }
}
