using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Application.Common;

/// <summary>
/// Tiempos objetivo de SLA por severidad para el demo. [VALIDAR CON DESARROLLO] con negocio real.
/// </summary>
public static class SlaCalculator
{
    public static int TargetMinutesFor(Severity severity) => severity switch
    {
        Severity.CRITICAL => 30,
        Severity.DEGRADED => 120,
        Severity.WARNING => 480,
        _ => 1440
    };

    public static DateTimeOffset DueAt(DateTimeOffset raisedAt, int targetMinutes) =>
        raisedAt.AddMinutes(targetMinutes);

    public static bool IsBreached(DateTimeOffset dueAt, DateTimeOffset? resolvedAt, DateTimeOffset now) =>
        (resolvedAt ?? now) > dueAt;
}
