namespace VsafeMonitor.Domain.Enums;

/// <summary>Tipos de nodo soportados por el arbol de condiciones de una AlarmRule.</summary>
public enum RuleConditionType
{
    EQUALS = 0,
    NOT_EQUALS = 1,
    GREATER_THAN = 2,
    LESS_THAN = 3,
    IN_RANGE = 4,
    AND = 5,
    OR = 6,
    /// <summary>Verdadero si existe un DeviceEvent del tipo indicado en Value dentro de la ventana de la regla.</summary>
    RECENT_EVENT_EXISTS = 7
}

public enum SlaPauseReason
{
    CUSTOMER_WAIT = 0,
    NO_ACCESS = 1,
    WAITING_FOR_PART = 2,
    SCHEDULED_MAINTENANCE = 3
}
