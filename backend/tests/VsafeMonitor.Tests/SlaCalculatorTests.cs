using VsafeMonitor.Application.Common;
using VsafeMonitor.Domain.Enums;
using Xunit;

namespace VsafeMonitor.Tests;

public class SlaCalculatorTests
{
    [Theory]
    [InlineData(Severity.CRITICAL, 30)]
    [InlineData(Severity.DEGRADED, 120)]
    [InlineData(Severity.WARNING, 480)]
    [InlineData(Severity.NORMAL, 1440)]
    public void TargetMinutesFor_MatchesExpectedSeverityMapping(Severity severity, int expectedMinutes)
    {
        Assert.Equal(expectedMinutes, SlaCalculator.TargetMinutesFor(severity));
    }

    [Fact]
    public void DueAt_AddsTargetMinutesToRaisedAt()
    {
        var raisedAt = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var dueAt = SlaCalculator.DueAt(raisedAt, 30);

        Assert.Equal(raisedAt.AddMinutes(30), dueAt);
    }

    [Fact]
    public void IsBreached_WhenResolvedAfterDueDate_ReturnsTrue()
    {
        var dueAt = new DateTimeOffset(2026, 1, 1, 12, 30, 0, TimeSpan.Zero);
        var resolvedAt = dueAt.AddMinutes(5);

        Assert.True(SlaCalculator.IsBreached(dueAt, resolvedAt, resolvedAt));
    }

    [Fact]
    public void IsBreached_WhenResolvedBeforeDueDate_ReturnsFalse()
    {
        var dueAt = new DateTimeOffset(2026, 1, 1, 12, 30, 0, TimeSpan.Zero);
        var resolvedAt = dueAt.AddMinutes(-5);

        Assert.False(SlaCalculator.IsBreached(dueAt, resolvedAt, resolvedAt));
    }

    [Fact]
    public void IsBreached_StillOpenPastDueDate_ReturnsTrue()
    {
        var dueAt = DateTimeOffset.UtcNow.AddMinutes(-10);
        var now = DateTimeOffset.UtcNow;

        Assert.True(SlaCalculator.IsBreached(dueAt, resolvedAt: null, now));
    }
}
