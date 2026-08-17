namespace VsafeMonitor.Domain.Enums;

/// <summary>
/// Catalogo de tipos de evento tecnico que un equipo VSAFE puede reportar.
/// Un DeviceEvent es el mensaje crudo; una AlarmRule decide si genera Alarm.
/// </summary>
public enum EventType
{
    DEVICE_OFFLINE = 0,
    INTERMITTENT_COMMUNICATION = 1,
    HIGH_CPU = 2,
    HIGH_MEMORY = 3,
    DISK_ALMOST_FULL = 4,
    APPLICATION_STOPPED = 5,
    SERVICE_STOPPED = 6,
    PRINTER_OUT_OF_PAPER = 7,
    PRINTER_JAM = 8,
    RECYCLER_DISCONNECTED = 9,
    BILL_JAM = 10,
    CASSETTE_ALMOST_FULL = 11,
    CASSETTE_FULL = 12,
    DENOMINATION_DEPLETED = 13,
    DOOR_OPEN = 14,
    VAULT_OPEN_AFTER_HOURS = 15,
    ABNORMAL_VIBRATION = 16,
    EXTREME_TEMPERATURE = 17,
    POWER_LOSS = 18,
    POSSIBLE_PHYSICAL_ATTACK = 19,
    HEARTBEAT = 20,
    TELEMETRY = 21,
    RECOVERY = 22,
    MAINTENANCE_OVERDUE = 23
}
