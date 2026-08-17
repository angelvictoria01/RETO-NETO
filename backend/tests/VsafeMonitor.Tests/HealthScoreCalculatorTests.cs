using VsafeMonitor.Application.Common;
using Xunit;

namespace VsafeMonitor.Tests;

public class HealthScoreCalculatorTests
{
    [Fact]
    public void OnlineWithoutAlarmsAndLowUsage_ReturnsHighScore()
    {
        var score = HealthScoreCalculator.Calculate(
            isOnline: true, activeCriticalAlarms: 0, activeDegradedAlarms: 0, activeWarningAlarms: 0,
            cpuPercent: 20, memPercent: 30, diskPercent: 25);

        Assert.Equal(100, score);
    }

    [Fact]
    public void Offline_LosesUptimeContribution()
    {
        var onlineScore = HealthScoreCalculator.Calculate(true, 0, 0, 0, 20, 20, 20);
        var offlineScore = HealthScoreCalculator.Calculate(false, 0, 0, 0, 20, 20, 20);

        Assert.True(offlineScore < onlineScore);
        Assert.Equal(onlineScore - 40, offlineScore);
    }

    [Fact]
    public void CriticalAlarm_ReducesScoreMoreThanWarning()
    {
        var withCritical = HealthScoreCalculator.Calculate(true, 1, 0, 0, 20, 20, 20);
        var withWarning = HealthScoreCalculator.Calculate(true, 0, 0, 1, 20, 20, 20);

        Assert.True(withCritical < withWarning);
    }

    [Fact]
    public void Score_NeverGoesBelowZero()
    {
        var score = HealthScoreCalculator.Calculate(false, 5, 5, 5, 100, 100, 100);
        Assert.Equal(0, score);
    }

    [Fact]
    public void Score_NeverExceeds100()
    {
        var score = HealthScoreCalculator.Calculate(true, 0, 0, 0, 0, 0, 0);
        Assert.Equal(100, score);
    }
}
