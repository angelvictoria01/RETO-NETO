using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using Xunit;

namespace VsafeMonitor.Tests.Rules;

public class RuleScopeMatcherTests
{
    private static readonly Guid ClientA = Guid.NewGuid();
    private static readonly Guid ClientB = Guid.NewGuid();
    private static readonly Guid BranchA = Guid.NewGuid();
    private static readonly Guid ModelA = Guid.NewGuid();
    private static readonly Guid DeviceA = Guid.NewGuid();

    [Fact]
    public void UnscopedRule_MatchesAnyDevice()
    {
        var rule = new AlarmRule { TriggerEventType = EventType.BILL_JAM, ResultingSeverity = Severity.CRITICAL };

        Assert.True(RuleScopeMatcher.Matches(rule, ClientA, BranchA, ModelA, DeviceA, null));
        Assert.True(RuleScopeMatcher.Matches(rule, ClientB, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), null));
    }

    [Fact]
    public void ClientScopedRule_DoesNotMatchOtherClient_TenantIsolation()
    {
        var rule = new AlarmRule { TriggerEventType = EventType.BILL_JAM, ResultingSeverity = Severity.CRITICAL, ScopeClientId = ClientA };

        Assert.True(RuleScopeMatcher.Matches(rule, ClientA, BranchA, ModelA, DeviceA, null));
        Assert.False(RuleScopeMatcher.Matches(rule, ClientB, BranchA, ModelA, DeviceA, null));
    }

    [Fact]
    public void BranchScopedRule_OnlyMatchesThatBranch()
    {
        var otherBranch = Guid.NewGuid();
        var rule = new AlarmRule { TriggerEventType = EventType.BILL_JAM, ResultingSeverity = Severity.CRITICAL, ScopeBranchId = BranchA };

        Assert.True(RuleScopeMatcher.Matches(rule, ClientA, BranchA, ModelA, DeviceA, null));
        Assert.False(RuleScopeMatcher.Matches(rule, ClientA, otherBranch, ModelA, DeviceA, null));
    }

    [Fact]
    public void DeviceModelScopedRule_OnlyMatchesThatModel()
    {
        var otherModel = Guid.NewGuid();
        var rule = new AlarmRule { TriggerEventType = EventType.BILL_JAM, ResultingSeverity = Severity.CRITICAL, ScopeDeviceModelId = ModelA };

        Assert.True(RuleScopeMatcher.Matches(rule, ClientA, BranchA, ModelA, DeviceA, null));
        Assert.False(RuleScopeMatcher.Matches(rule, ClientA, BranchA, otherModel, DeviceA, null));
    }

    [Fact]
    public void DeviceScopedRule_OnlyMatchesThatDevice()
    {
        var otherDevice = Guid.NewGuid();
        var rule = new AlarmRule { TriggerEventType = EventType.BILL_JAM, ResultingSeverity = Severity.CRITICAL, ScopeDeviceId = DeviceA };

        Assert.True(RuleScopeMatcher.Matches(rule, ClientA, BranchA, ModelA, DeviceA, null));
        Assert.False(RuleScopeMatcher.Matches(rule, ClientA, BranchA, ModelA, otherDevice, null));
    }

    [Fact]
    public void ComponentScopedRule_OnlyMatchesThatComponentType()
    {
        var rule = new AlarmRule { TriggerEventType = EventType.PRINTER_JAM, ResultingSeverity = Severity.DEGRADED, ScopeComponentType = ComponentType.PRINTER };

        Assert.True(RuleScopeMatcher.Matches(rule, ClientA, BranchA, ModelA, DeviceA, ComponentType.PRINTER));
        Assert.False(RuleScopeMatcher.Matches(rule, ClientA, BranchA, ModelA, DeviceA, ComponentType.CASSETTE));
        Assert.False(RuleScopeMatcher.Matches(rule, ClientA, BranchA, ModelA, DeviceA, null));
    }

    [Fact]
    public void MultiScopedRule_RequiresAllDimensionsToMatch()
    {
        var rule = new AlarmRule
        {
            TriggerEventType = EventType.BILL_JAM,
            ResultingSeverity = Severity.CRITICAL,
            ScopeClientId = ClientA,
            ScopeBranchId = BranchA
        };

        Assert.True(RuleScopeMatcher.Matches(rule, ClientA, BranchA, ModelA, DeviceA, null));
        Assert.False(RuleScopeMatcher.Matches(rule, ClientA, Guid.NewGuid(), ModelA, DeviceA, null));
        Assert.False(RuleScopeMatcher.Matches(rule, ClientB, BranchA, ModelA, DeviceA, null));
    }
}
