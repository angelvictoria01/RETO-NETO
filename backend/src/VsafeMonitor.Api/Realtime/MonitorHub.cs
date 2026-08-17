using Microsoft.AspNetCore.SignalR;

namespace VsafeMonitor.Api.Realtime;

/// <summary>
/// Hub de solo difusion: el servidor empuja actualizaciones (equipos, alarmas, incidentes,
/// tickets, acciones remotas) a todos los clientes conectados. Ver DeviceStateChanged,
/// AlarmRaised, AlarmUpdated, IncidentUpdated, TicketUpdated, RemoteActionUpdated en el cliente.
/// </summary>
public class MonitorHub : Hub
{
}
