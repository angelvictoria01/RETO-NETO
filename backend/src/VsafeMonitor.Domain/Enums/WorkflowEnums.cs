namespace VsafeMonitor.Domain.Enums;

/// <summary>
/// Estados de una alarma. Las transiciones validas entre estados estan definidas en
/// VsafeMonitor.Application.Rules.AlarmStateMachine, no todas las combinaciones son validas.
/// </summary>
public enum AlarmStatus
{
    NEW = 0,
    UNASSIGNED = 1,
    ASSIGNED = 2,
    ACKNOWLEDGED = 3,
    DIAGNOSING = 4,
    REMOTE_ATTENTION = 5,
    WAITING_FOR_CUSTOMER = 6,
    WAITING_FOR_PART = 7,
    VISIT_SCHEDULED = 8,
    TECHNICIAN_ON_SITE = 9,
    RESOLVED = 10,
    CLOSED = 11,
    REOPENED = 12,
    FALSE_POSITIVE = 13,
    DUPLICATE = 14,
    SUPPRESSED = 15,
    MAINTENANCE = 16
}

/// <summary>Motivo registrado en cada AlarmStateTransition (para auditoria, no siempre aplica).</summary>
public enum AlarmPriority
{
    LOW = 0,
    MEDIUM = 1,
    HIGH = 2,
    CRITICAL = 3
}

public enum IncidentStatus
{
    OPEN = 0,
    IN_PROGRESS = 1,
    RESOLVED = 2,
    CLOSED = 3
}

public enum TicketStatus
{
    OPEN = 0,
    IN_PROGRESS = 1,
    PENDING = 2,
    RESOLVED = 3,
    CLOSED = 4
}

public enum TicketPriority
{
    LOW = 0,
    MEDIUM = 1,
    HIGH = 2,
    CRITICAL = 3
}

public enum UserRole
{
    ADMIN = 0,
    MONITORISTA = 1,
    SOPORTE = 2,
    SUPERVISOR = 3,
    DIRECCION = 4,
    CLIENTE = 5
}

public enum AlertChannel
{
    IN_APP = 0,
    EMAIL = 1,
    SMS = 2
}

public enum RemoteActionType
{
    REMOTE_DIAGNOSTIC = 0,
    RESTART_SERVICE = 1,
    RESTART_APPLICATION = 2,
    REBOOT_DEVICE = 3,
    CLEAR_JAM = 4,
    UNLOCK_DOOR_REMOTE = 5,
    PING = 6
}

public enum RemoteActionStatus
{
    PENDING = 0,
    SENT = 1,
    ACKED = 2,
    COMPLETED = 3,
    FAILED = 4,
    TIMEOUT = 5
}

public enum ComponentType
{
    CPU = 0,
    MEMORY = 1,
    DISK = 2,
    PRINTER = 3,
    CASH_RECYCLER_MODULE = 4,
    CASSETTE = 5,
    DOOR_SENSOR = 6,
    VAULT_SENSOR = 7,
    VIBRATION_SENSOR = 8,
    TEMPERATURE_SENSOR = 9,
    POWER_SUPPLY = 10,
    APPLICATION_SERVICE = 11,
    NETWORK_INTERFACE = 12,
    CARD_READER = 13,
    TOUCH_SCREEN = 14
}

public enum ComponentStatus
{
    NORMAL = 0,
    WARNING = 1,
    DEGRADED = 2,
    CRITICAL = 3,
    UNKNOWN = 4
}
