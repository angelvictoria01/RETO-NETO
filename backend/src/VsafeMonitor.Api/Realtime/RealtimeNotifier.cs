using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Api.Mapping;
using VsafeMonitor.Application.RealTime;
using VsafeMonitor.Application.Rules;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Api.Realtime;

public class RealtimeNotifier : IRealtimeNotifier
{
    private readonly IHubContext<MonitorHub> _hub;
    private readonly VsafeDbContext _db;

    public RealtimeNotifier(IHubContext<MonitorHub> hub, VsafeDbContext db)
    {
        _hub = hub;
        _db = db;
    }

    public async Task NotifyDeviceUpdatedAsync(Guid deviceId, CancellationToken ct = default)
    {
        var device = await _db.Devices.Include(d => d.Client).Include(d => d.Branch).Include(d => d.DeviceModel)
            .FirstOrDefaultAsync(d => d.Id == deviceId, ct);
        if (device is null) return;

        var candidates = await _db.Alarms.Where(a => a.DeviceId == deviceId).Select(a => a.Status).ToListAsync(ct);
        var activeAlarms = candidates.Count(AlarmStateMachine.IsActive);

        await _hub.Clients.All.SendAsync("DeviceUpdated", DtoMappers.ToListItemDto(device, activeAlarms), ct);
    }

    public async Task NotifyAlarmRaisedAsync(Guid alarmId, CancellationToken ct = default)
    {
        var alarm = await LoadAlarmAsync(alarmId, ct);
        if (alarm is null) return;
        await _hub.Clients.All.SendAsync("AlarmRaised", DtoMappers.ToAlarmDto(alarm), ct);
    }

    public async Task NotifyAlarmUpdatedAsync(Guid alarmId, CancellationToken ct = default)
    {
        var alarm = await LoadAlarmAsync(alarmId, ct);
        if (alarm is null) return;
        await _hub.Clients.All.SendAsync("AlarmUpdated", DtoMappers.ToAlarmDto(alarm), ct);
    }

    public async Task NotifyIncidentUpdatedAsync(Guid incidentId, CancellationToken ct = default)
    {
        var incident = await _db.Incidents
            .Include(i => i.Device).Include(i => i.Client).Include(i => i.Branch)
            .Include(i => i.AssignedToUser).Include(i => i.IncidentAlarms)
            .Include(i => i.Comments).ThenInclude(c => c.User)
            .Include(i => i.EvidenceItems).ThenInclude(e => e.UploadedByUser)
            .Include(i => i.SlaPauses).ThenInclude(p => p.StartedByUser)
            .Include(i => i.SlaPauses).ThenInclude(p => p.EndedByUser)
            .FirstOrDefaultAsync(i => i.Id == incidentId, ct);
        if (incident is null) return;
        await _hub.Clients.All.SendAsync("IncidentUpdated", DtoMappers.ToIncidentDto(incident), ct);
    }

    public async Task NotifyTicketUpdatedAsync(Guid ticketId, CancellationToken ct = default)
    {
        var ticket = await _db.Tickets
            .Include(t => t.AssignedToUser).Include(t => t.CreatedByUser)
            .Include(t => t.Parts)
            .Include(t => t.EvidenceItems).ThenInclude(e => e.UploadedByUser)
            .FirstOrDefaultAsync(t => t.Id == ticketId, ct);
        if (ticket is null) return;
        await _hub.Clients.All.SendAsync("TicketUpdated", DtoMappers.ToTicketDto(ticket), ct);
    }

    public async Task NotifyRemoteActionUpdatedAsync(Guid remoteActionId, CancellationToken ct = default)
    {
        var action = await _db.RemoteActions
            .Include(r => r.Device).Include(r => r.RequestedByUser)
            .FirstOrDefaultAsync(r => r.Id == remoteActionId, ct);
        if (action is null) return;
        await _hub.Clients.All.SendAsync("RemoteActionUpdated", DtoMappers.ToRemoteActionDto(action), ct);
    }

    private Task<Domain.Entities.Alarm?> LoadAlarmAsync(Guid alarmId, CancellationToken ct) =>
        _db.Alarms
            .Include(a => a.Device).ThenInclude(d => d.Client)
            .Include(a => a.Device).ThenInclude(d => d.Branch)
            .Include(a => a.Component)
            .Include(a => a.AssignedToUser)
            .Include(a => a.AcknowledgedByUser)
            .FirstOrDefaultAsync(a => a.Id == alarmId, ct);
}
