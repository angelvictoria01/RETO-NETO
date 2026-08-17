using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Enums;
using Xunit;

namespace VsafeMonitor.Tests.Rules;

public class AlarmStateMachineTests
{
    [Theory]
    [InlineData(AlarmStatus.NEW, AlarmStatus.ACKNOWLEDGED)]
    [InlineData(AlarmStatus.NEW, AlarmStatus.ASSIGNED)]
    [InlineData(AlarmStatus.ACKNOWLEDGED, AlarmStatus.DIAGNOSING)]
    [InlineData(AlarmStatus.DIAGNOSING, AlarmStatus.WAITING_FOR_PART)]
    [InlineData(AlarmStatus.WAITING_FOR_PART, AlarmStatus.VISIT_SCHEDULED)]
    [InlineData(AlarmStatus.VISIT_SCHEDULED, AlarmStatus.TECHNICIAN_ON_SITE)]
    [InlineData(AlarmStatus.TECHNICIAN_ON_SITE, AlarmStatus.RESOLVED)]
    [InlineData(AlarmStatus.RESOLVED, AlarmStatus.CLOSED)]
    [InlineData(AlarmStatus.CLOSED, AlarmStatus.REOPENED)]
    [InlineData(AlarmStatus.REOPENED, AlarmStatus.ACKNOWLEDGED)]
    [InlineData(AlarmStatus.NEW, AlarmStatus.FALSE_POSITIVE)]
    [InlineData(AlarmStatus.ACKNOWLEDGED, AlarmStatus.SUPPRESSED)]
    [InlineData(AlarmStatus.SUPPRESSED, AlarmStatus.RESOLVED)]
    public void CanTransition_ValidTransitions_ReturnsTrue(AlarmStatus from, AlarmStatus to)
    {
        Assert.True(AlarmStateMachine.CanTransition(from, to));
    }

    [Theory]
    [InlineData(AlarmStatus.CLOSED, AlarmStatus.ACKNOWLEDGED)] // cerrada no puede volver directo a reconocida, debe reabrirse primero
    [InlineData(AlarmStatus.DUPLICATE, AlarmStatus.RESOLVED)] // duplicada solo puede reabrirse
    [InlineData(AlarmStatus.FALSE_POSITIVE, AlarmStatus.DIAGNOSING)] // falso positivo solo puede reabrirse
    [InlineData(AlarmStatus.NEW, AlarmStatus.TECHNICIAN_ON_SITE)] // salto invalido sin pasar por el flujo
    [InlineData(AlarmStatus.RESOLVED, AlarmStatus.DIAGNOSING)] // ya resuelta no regresa a diagnostico sin reabrir
    public void CanTransition_InvalidTransitions_ReturnsFalse(AlarmStatus from, AlarmStatus to)
    {
        Assert.False(AlarmStateMachine.CanTransition(from, to));
    }

    [Theory]
    [InlineData(AlarmStatus.RESOLVED)]
    [InlineData(AlarmStatus.CLOSED)]
    [InlineData(AlarmStatus.FALSE_POSITIVE)]
    [InlineData(AlarmStatus.DUPLICATE)]
    public void IsTerminal_TerminalStatuses_ReturnsTrue(AlarmStatus status)
    {
        Assert.True(AlarmStateMachine.IsTerminal(status));
    }

    [Theory]
    [InlineData(AlarmStatus.NEW)]
    [InlineData(AlarmStatus.ACKNOWLEDGED)]
    [InlineData(AlarmStatus.DIAGNOSING)]
    public void IsTerminal_NonTerminalStatuses_ReturnsFalse(AlarmStatus status)
    {
        Assert.False(AlarmStateMachine.IsTerminal(status));
    }

    [Fact]
    public void IsActive_ExcludesSuppressedAndMaintenance()
    {
        Assert.False(AlarmStateMachine.IsActive(AlarmStatus.SUPPRESSED));
        Assert.False(AlarmStateMachine.IsActive(AlarmStatus.MAINTENANCE));
        Assert.False(AlarmStateMachine.IsActive(AlarmStatus.CLOSED));
        Assert.True(AlarmStateMachine.IsActive(AlarmStatus.NEW));
        Assert.True(AlarmStateMachine.IsActive(AlarmStatus.ACKNOWLEDGED));
    }
}
