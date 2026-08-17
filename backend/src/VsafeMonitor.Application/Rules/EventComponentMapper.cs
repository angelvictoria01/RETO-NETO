using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Application.Rules;

/// <summary>Infiere que tipo de componente esta relacionado a un tipo de evento, para poblar Alarm.ComponentId.</summary>
public static class EventComponentMapper
{
    private static readonly Dictionary<EventType, ComponentType> Map = new()
    {
        [EventType.HIGH_CPU] = ComponentType.CPU,
        [EventType.HIGH_MEMORY] = ComponentType.MEMORY,
        [EventType.DISK_ALMOST_FULL] = ComponentType.DISK,
        [EventType.PRINTER_OUT_OF_PAPER] = ComponentType.PRINTER,
        [EventType.PRINTER_JAM] = ComponentType.PRINTER,
        [EventType.RECYCLER_DISCONNECTED] = ComponentType.CASH_RECYCLER_MODULE,
        [EventType.BILL_JAM] = ComponentType.CASH_RECYCLER_MODULE,
        [EventType.CASSETTE_ALMOST_FULL] = ComponentType.CASSETTE,
        [EventType.CASSETTE_FULL] = ComponentType.CASSETTE,
        [EventType.DENOMINATION_DEPLETED] = ComponentType.CASSETTE,
        [EventType.DOOR_OPEN] = ComponentType.DOOR_SENSOR,
        [EventType.VAULT_OPEN_AFTER_HOURS] = ComponentType.VAULT_SENSOR,
        [EventType.ABNORMAL_VIBRATION] = ComponentType.VIBRATION_SENSOR,
        [EventType.EXTREME_TEMPERATURE] = ComponentType.TEMPERATURE_SENSOR,
        [EventType.POWER_LOSS] = ComponentType.POWER_SUPPLY,
        [EventType.INTERMITTENT_COMMUNICATION] = ComponentType.NETWORK_INTERFACE
    };

    public static ComponentType? InferComponentType(EventType eventType) =>
        Map.TryGetValue(eventType, out var componentType) ? componentType : null;
}
