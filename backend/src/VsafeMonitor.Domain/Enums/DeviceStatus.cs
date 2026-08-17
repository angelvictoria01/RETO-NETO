namespace VsafeMonitor.Domain.Enums;

/// <summary>
/// Estado operativo visible del equipo. Independiente de OnlineStatus (conectividad).
/// </summary>
public enum DeviceStatus
{
    ONLINE = 0,
    ONLINE_WITH_WARNING = 1,
    DEGRADED = 2,
    PARTIAL_SERVICE = 3,
    OUT_OF_SERVICE = 4,
    OFFLINE = 5,
    MAINTENANCE = 6,
    SECURITY_LOCK = 7,
    WAITING_FOR_PART = 8,
    RETIRED = 9,
    UNKNOWN = 10
}
