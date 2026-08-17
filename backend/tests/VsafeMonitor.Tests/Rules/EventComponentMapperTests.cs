using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Enums;
using Xunit;

namespace VsafeMonitor.Tests.Rules;

public class EventComponentMapperTests
{
    [Theory]
    [InlineData(EventType.PRINTER_JAM, ComponentType.PRINTER)]
    [InlineData(EventType.BILL_JAM, ComponentType.CASH_RECYCLER_MODULE)]
    [InlineData(EventType.HIGH_CPU, ComponentType.CPU)]
    public void InferComponentType_MappedEventType_ReturnsExpectedComponent(EventType eventType, ComponentType expected)
    {
        Assert.Equal(expected, EventComponentMapper.InferComponentType(eventType));
    }

    [Theory]
    [InlineData(EventType.MAINTENANCE_OVERDUE)]
    [InlineData(EventType.DEVICE_OFFLINE)]
    [InlineData(EventType.RECOVERY)]
    [InlineData(EventType.APPLICATION_STOPPED)]
    public void InferComponentType_UnmappedEventType_ReturnsNull_NotDefaultEnumValue(EventType eventType)
    {
        // Regresion: Dictionary<EventType, ComponentType>.GetValueOrDefault() en un tipo de valor
        // no-nullable regresaba default(ComponentType) = CPU (valor 0) para claves ausentes en vez
        // de null, atribuyendo incorrectamente alarmas de mantenimiento/conectividad a la CPU.
        Assert.Null(EventComponentMapper.InferComponentType(eventType));
    }
}
