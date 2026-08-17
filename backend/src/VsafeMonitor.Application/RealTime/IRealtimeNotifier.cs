namespace VsafeMonitor.Application.RealTime;

/// <summary>
/// Puerto de salida hacia el mecanismo de tiempo real (SignalR). La implementacion
/// concreta vive en VsafeMonitor.Api para no acoplar Infrastructure a ASP.NET Core SignalR.
/// </summary>
public interface IRealtimeNotifier
{
    Task NotifyDeviceUpdatedAsync(Guid deviceId, CancellationToken ct = default);
    Task NotifyAlarmRaisedAsync(Guid alarmId, CancellationToken ct = default);
    Task NotifyAlarmUpdatedAsync(Guid alarmId, CancellationToken ct = default);
    Task NotifyIncidentUpdatedAsync(Guid incidentId, CancellationToken ct = default);
    Task NotifyTicketUpdatedAsync(Guid ticketId, CancellationToken ct = default);
    Task NotifyRemoteActionUpdatedAsync(Guid remoteActionId, CancellationToken ct = default);
}
