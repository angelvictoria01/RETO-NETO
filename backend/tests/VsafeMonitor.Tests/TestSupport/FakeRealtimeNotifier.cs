using VsafeMonitor.Application.RealTime;

namespace VsafeMonitor.Tests.TestSupport;

/// <summary>
/// Doble de prueba para IRealtimeNotifier: registra cada llamada en vez de emitir por SignalR,
/// para verificar que el sistema efectivamente dispara actualizaciones en tiempo real.
/// </summary>
public class FakeRealtimeNotifier : IRealtimeNotifier
{
    public List<Guid> DeviceUpdates { get; } = new();
    public List<Guid> AlarmRaised { get; } = new();
    public List<Guid> AlarmUpdated { get; } = new();
    public List<Guid> IncidentUpdated { get; } = new();
    public List<Guid> TicketUpdated { get; } = new();
    public List<Guid> RemoteActionUpdated { get; } = new();

    public Task NotifyDeviceUpdatedAsync(Guid deviceId, CancellationToken ct = default)
    {
        DeviceUpdates.Add(deviceId);
        return Task.CompletedTask;
    }

    public Task NotifyAlarmRaisedAsync(Guid alarmId, CancellationToken ct = default)
    {
        AlarmRaised.Add(alarmId);
        return Task.CompletedTask;
    }

    public Task NotifyAlarmUpdatedAsync(Guid alarmId, CancellationToken ct = default)
    {
        AlarmUpdated.Add(alarmId);
        return Task.CompletedTask;
    }

    public Task NotifyIncidentUpdatedAsync(Guid incidentId, CancellationToken ct = default)
    {
        IncidentUpdated.Add(incidentId);
        return Task.CompletedTask;
    }

    public Task NotifyTicketUpdatedAsync(Guid ticketId, CancellationToken ct = default)
    {
        TicketUpdated.Add(ticketId);
        return Task.CompletedTask;
    }

    public Task NotifyRemoteActionUpdatedAsync(Guid remoteActionId, CancellationToken ct = default)
    {
        RemoteActionUpdated.Add(remoteActionId);
        return Task.CompletedTask;
    }
}
