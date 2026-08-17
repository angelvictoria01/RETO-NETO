namespace VsafeMonitor.Application.Common;

/// <summary>
/// Formula de Health Score para el demo: 40% disponibilidad, 40% ausencia de alarmas activas
/// ponderadas por severidad, 20% uso de recursos. [VALIDAR CON DESARROLLO] ajustar pesos con negocio real.
/// </summary>
public static class HealthScoreCalculator
{
    public static int Calculate(bool isOnline, int activeCriticalAlarms, int activeDegradedAlarms,
        int activeWarningAlarms, double? cpuPercent, double? memPercent, double? diskPercent)
    {
        double uptimeScore = isOnline ? 40 : 0;

        double alarmPenalty = (activeCriticalAlarms * 25) + (activeDegradedAlarms * 12) + (activeWarningAlarms * 5);
        double alarmScore = Math.Max(0, 40 - alarmPenalty);

        double cpu = cpuPercent ?? 0;
        double mem = memPercent ?? 0;
        double disk = diskPercent ?? 0;
        double avgUsage = (cpu + mem + disk) / 3.0;
        double resourceScore = Math.Max(0, 20 - (avgUsage > 80 ? (avgUsage - 80) : 0));

        var total = uptimeScore + alarmScore + resourceScore;
        return (int)Math.Round(Math.Clamp(total, 0, 100));
    }
}
