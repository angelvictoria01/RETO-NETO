using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Application.Common;
using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly VsafeDbContext _db;

    public DashboardController(VsafeDbContext db)
    {
        _db = db;
    }

    /// <summary>KPIs ejecutivos: equipos por estado, alarmas activas por severidad, incidentes/tickets abiertos, SLA.</summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(DashboardSummaryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary()
    {
        var devices = await _db.Devices.Include(d => d.Client).ToListAsync();
        var totalDevices = devices.Count;
        var online = devices.Count(d => d.IsOnline);

        var statusBreakdown = devices.GroupBy(d => d.Status)
            .Select(g => new DeviceStatusBreakdownDto(g.Key.ToString(), g.Count()))
            .OrderBy(s => s.Status)
            .ToList();

        var allAlarmStatusSeverity = await _db.Alarms.Select(a => new { a.Status, a.Severity }).ToListAsync();
        var activeAlarms = allAlarmStatusSeverity.Where(a => AlarmStateMachine.IsActive(a.Status)).Select(a => a.Severity).ToList();

        var openIncidents = await _db.Incidents.CountAsync(i => i.Status == IncidentStatus.OPEN || i.Status == IncidentStatus.IN_PROGRESS);
        var openTickets = await _db.Tickets.CountAsync(t => t.Status == TicketStatus.OPEN || t.Status == TicketStatus.IN_PROGRESS || t.Status == TicketStatus.PENDING);

        var closedIncidents = await _db.Incidents.Where(i => i.Status == IncidentStatus.CLOSED).ToListAsync();
        var slaCompliance = closedIncidents.Count == 0 ? 100.0
            : 100.0 * closedIncidents.Count(i => !i.SlaBreached) / closedIncidents.Count;

        var clientHealth = devices.GroupBy(d => new { d.ClientId, d.Client.Name })
            .Select(g => new ClientHealthDto(
                g.Key.ClientId, g.Key.Name, g.Count(),
                Math.Round(g.Average(d => d.HealthScore), 1),
                0))
            .ToList();

        var alarmsWithClient = await _db.Alarms.Include(a => a.Device)
            .Select(a => new { a.Status, ClientId = a.Device.ClientId })
            .ToListAsync();
        var clientActiveAlarms = alarmsWithClient
            .Where(a => AlarmStateMachine.IsActive(a.Status))
            .GroupBy(a => a.ClientId)
            .ToDictionary(g => g.Key, g => g.Count());

        clientHealth = clientHealth.Select(c => c with { ActiveAlarms = clientActiveAlarms.GetValueOrDefault(c.ClientId) }).ToList();

        var summary = new DashboardSummaryDto(
            totalDevices,
            online,
            totalDevices - online,
            devices.Count(d => d.Status == DeviceStatus.ONLINE_WITH_WARNING),
            devices.Count(d => d.Status == DeviceStatus.DEGRADED),
            devices.Count(d => d.Status == DeviceStatus.OUT_OF_SERVICE),
            devices.Count(d => d.Status == DeviceStatus.MAINTENANCE),
            activeAlarms.Count(s => s == Severity.CRITICAL),
            activeAlarms.Count(s => s == Severity.DEGRADED),
            activeAlarms.Count(s => s == Severity.WARNING),
            openIncidents,
            openTickets,
            totalDevices == 0 ? 0 : Math.Round(devices.Average(d => d.HealthScore), 1),
            Math.Round(slaCompliance, 1),
            statusBreakdown,
            clientHealth);

        return Ok(summary);
    }
}
