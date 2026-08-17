using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Domain.Rules;
using Xunit;

namespace VsafeMonitor.Tests.Rules;

public class RuleConditionEvaluatorTests
{
    private readonly RuleConditionEvaluator _evaluator = new();
    private static readonly List<RecentEventInfo> NoRecentEvents = new();

    [Fact]
    public void Equals_MatchingValue_ReturnsTrue()
    {
        var node = new RuleConditionNode { Type = RuleConditionType.EQUALS, Field = "afterHours", Value = "1" };
        var context = new Dictionary<string, string> { ["afterHours"] = "1" };

        Assert.True(_evaluator.Evaluate(node, context, NoRecentEvents));
    }

    [Fact]
    public void Equals_DifferentValue_ReturnsFalse()
    {
        var node = new RuleConditionNode { Type = RuleConditionType.EQUALS, Field = "afterHours", Value = "1" };
        var context = new Dictionary<string, string> { ["afterHours"] = "0" };

        Assert.False(_evaluator.Evaluate(node, context, NoRecentEvents));
    }

    [Fact]
    public void NotEquals_DifferentValue_ReturnsTrue()
    {
        var node = new RuleConditionNode { Type = RuleConditionType.NOT_EQUALS, Field = "eventType", Value = "BILL_JAM" };
        var context = new Dictionary<string, string> { ["eventType"] = "DOOR_OPEN" };

        Assert.True(_evaluator.Evaluate(node, context, NoRecentEvents));
    }

    [Theory]
    [InlineData("95", true)]
    [InlineData("90", false)]
    [InlineData("50", false)]
    public void GreaterThan_ComparesNumericField(string cpu, bool expected)
    {
        var node = new RuleConditionNode { Type = RuleConditionType.GREATER_THAN, Field = "cpuPercent", Value = "90" };
        var context = new Dictionary<string, string> { ["cpuPercent"] = cpu };

        Assert.Equal(expected, _evaluator.Evaluate(node, context, NoRecentEvents));
    }

    [Theory]
    [InlineData("5", true)]
    [InlineData("10", false)]
    public void LessThan_ComparesNumericField(string disk, bool expected)
    {
        var node = new RuleConditionNode { Type = RuleConditionType.LESS_THAN, Field = "diskFreePercent", Value = "10" };
        var context = new Dictionary<string, string> { ["diskFreePercent"] = disk };

        Assert.Equal(expected, _evaluator.Evaluate(node, context, NoRecentEvents));
    }

    [Theory]
    [InlineData("50", true)]
    [InlineData("10", true)]
    [InlineData("90", true)]
    [InlineData("9", false)]
    [InlineData("91", false)]
    public void InRange_ChecksBounds(string value, bool expected)
    {
        var node = new RuleConditionNode { Type = RuleConditionType.IN_RANGE, Field = "cpuPercent", Min = 10, Max = 90 };
        var context = new Dictionary<string, string> { ["cpuPercent"] = value };

        Assert.Equal(expected, _evaluator.Evaluate(node, context, NoRecentEvents));
    }

    [Fact]
    public void And_AllChildrenTrue_ReturnsTrue()
    {
        var node = new RuleConditionNode
        {
            Type = RuleConditionType.AND,
            Children = new List<RuleConditionNode>
            {
                new() { Type = RuleConditionType.EQUALS, Field = "a", Value = "1" },
                new() { Type = RuleConditionType.EQUALS, Field = "b", Value = "2" }
            }
        };
        var context = new Dictionary<string, string> { ["a"] = "1", ["b"] = "2" };

        Assert.True(_evaluator.Evaluate(node, context, NoRecentEvents));
    }

    [Fact]
    public void And_OneChildFalse_ReturnsFalse()
    {
        var node = new RuleConditionNode
        {
            Type = RuleConditionType.AND,
            Children = new List<RuleConditionNode>
            {
                new() { Type = RuleConditionType.EQUALS, Field = "a", Value = "1" },
                new() { Type = RuleConditionType.EQUALS, Field = "b", Value = "WRONG" }
            }
        };
        var context = new Dictionary<string, string> { ["a"] = "1", ["b"] = "2" };

        Assert.False(_evaluator.Evaluate(node, context, NoRecentEvents));
    }

    [Fact]
    public void Or_OneChildTrue_ReturnsTrue()
    {
        var node = new RuleConditionNode
        {
            Type = RuleConditionType.OR,
            Children = new List<RuleConditionNode>
            {
                new() { Type = RuleConditionType.EQUALS, Field = "a", Value = "WRONG" },
                new() { Type = RuleConditionType.EQUALS, Field = "b", Value = "2" }
            }
        };
        var context = new Dictionary<string, string> { ["a"] = "1", ["b"] = "2" };

        Assert.True(_evaluator.Evaluate(node, context, NoRecentEvents));
    }

    [Fact]
    public void Or_AllChildrenFalse_ReturnsFalse()
    {
        var node = new RuleConditionNode
        {
            Type = RuleConditionType.OR,
            Children = new List<RuleConditionNode>
            {
                new() { Type = RuleConditionType.EQUALS, Field = "a", Value = "WRONG" },
                new() { Type = RuleConditionType.EQUALS, Field = "b", Value = "WRONG" }
            }
        };
        var context = new Dictionary<string, string> { ["a"] = "1", ["b"] = "2" };

        Assert.False(_evaluator.Evaluate(node, context, NoRecentEvents));
    }

    [Fact]
    public void RecentEventExists_EventPresent_ReturnsTrue()
    {
        var node = new RuleConditionNode { Type = RuleConditionType.RECENT_EVENT_EXISTS, Value = "ABNORMAL_VIBRATION" };
        var recentEvents = new List<RecentEventInfo> { new(EventType.ABNORMAL_VIBRATION, DateTimeOffset.UtcNow) };

        Assert.True(_evaluator.Evaluate(node, new Dictionary<string, string>(), recentEvents));
    }

    [Fact]
    public void RecentEventExists_EventAbsent_ReturnsFalse()
    {
        var node = new RuleConditionNode { Type = RuleConditionType.RECENT_EVENT_EXISTS, Value = "ABNORMAL_VIBRATION" };
        var recentEvents = new List<RecentEventInfo> { new(EventType.EXTREME_TEMPERATURE, DateTimeOffset.UtcNow) };

        Assert.False(_evaluator.Evaluate(node, new Dictionary<string, string>(), recentEvents));
    }

    [Fact]
    public void AttackComboCondition_RequiresBothVibrationAndTemperature()
    {
        // Regla 13: AND(RECENT_EVENT_EXISTS(VIBRATION), RECENT_EVENT_EXISTS(TEMPERATURE))
        var node = new RuleConditionNode
        {
            Type = RuleConditionType.AND,
            Children = new List<RuleConditionNode>
            {
                new() { Type = RuleConditionType.RECENT_EVENT_EXISTS, Value = "ABNORMAL_VIBRATION" },
                new() { Type = RuleConditionType.RECENT_EVENT_EXISTS, Value = "EXTREME_TEMPERATURE" }
            }
        };

        var onlyVibration = new List<RecentEventInfo> { new(EventType.ABNORMAL_VIBRATION, DateTimeOffset.UtcNow) };
        var both = new List<RecentEventInfo>
        {
            new(EventType.ABNORMAL_VIBRATION, DateTimeOffset.UtcNow),
            new(EventType.EXTREME_TEMPERATURE, DateTimeOffset.UtcNow)
        };

        Assert.False(_evaluator.Evaluate(node, new Dictionary<string, string>(), onlyVibration));
        Assert.True(_evaluator.Evaluate(node, new Dictionary<string, string>(), both));
    }
}
