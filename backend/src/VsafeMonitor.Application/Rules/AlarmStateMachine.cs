using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Application.Rules;

/// <summary>
/// Grafo de transiciones validas entre estados de Alarm. Pura logica, sin dependencias externas
/// para ser facilmente probada (transiciones validas e invalidas).
/// </summary>
public static class AlarmStateMachine
{
    private static readonly Dictionary<AlarmStatus, HashSet<AlarmStatus>> Transitions = new()
    {
        [AlarmStatus.NEW] = new() { AlarmStatus.UNASSIGNED, AlarmStatus.ASSIGNED, AlarmStatus.ACKNOWLEDGED, AlarmStatus.FALSE_POSITIVE, AlarmStatus.DUPLICATE, AlarmStatus.SUPPRESSED, AlarmStatus.RESOLVED },
        [AlarmStatus.UNASSIGNED] = new() { AlarmStatus.ASSIGNED, AlarmStatus.ACKNOWLEDGED, AlarmStatus.FALSE_POSITIVE, AlarmStatus.DUPLICATE, AlarmStatus.SUPPRESSED, AlarmStatus.RESOLVED },
        [AlarmStatus.ASSIGNED] = new() { AlarmStatus.UNASSIGNED, AlarmStatus.ACKNOWLEDGED, AlarmStatus.FALSE_POSITIVE, AlarmStatus.DUPLICATE, AlarmStatus.SUPPRESSED, AlarmStatus.RESOLVED },
        [AlarmStatus.ACKNOWLEDGED] = new() { AlarmStatus.DIAGNOSING, AlarmStatus.RESOLVED, AlarmStatus.FALSE_POSITIVE, AlarmStatus.SUPPRESSED },
        [AlarmStatus.DIAGNOSING] = new() { AlarmStatus.REMOTE_ATTENTION, AlarmStatus.WAITING_FOR_CUSTOMER, AlarmStatus.WAITING_FOR_PART, AlarmStatus.VISIT_SCHEDULED, AlarmStatus.RESOLVED, AlarmStatus.SUPPRESSED },
        [AlarmStatus.REMOTE_ATTENTION] = new() { AlarmStatus.DIAGNOSING, AlarmStatus.WAITING_FOR_PART, AlarmStatus.RESOLVED },
        [AlarmStatus.WAITING_FOR_CUSTOMER] = new() { AlarmStatus.DIAGNOSING, AlarmStatus.RESOLVED },
        [AlarmStatus.WAITING_FOR_PART] = new() { AlarmStatus.VISIT_SCHEDULED, AlarmStatus.DIAGNOSING, AlarmStatus.RESOLVED },
        [AlarmStatus.VISIT_SCHEDULED] = new() { AlarmStatus.TECHNICIAN_ON_SITE, AlarmStatus.RESOLVED },
        [AlarmStatus.TECHNICIAN_ON_SITE] = new() { AlarmStatus.RESOLVED, AlarmStatus.WAITING_FOR_PART },
        [AlarmStatus.RESOLVED] = new() { AlarmStatus.CLOSED, AlarmStatus.REOPENED },
        [AlarmStatus.CLOSED] = new() { AlarmStatus.REOPENED },
        [AlarmStatus.REOPENED] = new() { AlarmStatus.ACKNOWLEDGED, AlarmStatus.DIAGNOSING, AlarmStatus.ASSIGNED, AlarmStatus.UNASSIGNED },
        [AlarmStatus.FALSE_POSITIVE] = new() { AlarmStatus.REOPENED },
        [AlarmStatus.DUPLICATE] = new() { AlarmStatus.REOPENED },
        [AlarmStatus.SUPPRESSED] = new() { AlarmStatus.UNASSIGNED, AlarmStatus.ACKNOWLEDGED, AlarmStatus.RESOLVED },
        [AlarmStatus.MAINTENANCE] = new() { AlarmStatus.UNASSIGNED, AlarmStatus.RESOLVED },
    };

    public static bool CanTransition(AlarmStatus from, AlarmStatus to) =>
        from == to || (Transitions.TryGetValue(from, out var set) && set.Contains(to));

    public static IReadOnlySet<AlarmStatus> ValidNextStates(AlarmStatus from) =>
        Transitions.TryGetValue(from, out var set) ? set : new HashSet<AlarmStatus>();

    /// <summary>Estados finales: la alarma ya no requiere atencion ni cuenta como "activa".</summary>
    public static readonly IReadOnlySet<AlarmStatus> TerminalStatuses = new HashSet<AlarmStatus>
    {
        AlarmStatus.RESOLVED, AlarmStatus.CLOSED, AlarmStatus.FALSE_POSITIVE, AlarmStatus.DUPLICATE
    };

    public static bool IsTerminal(AlarmStatus status) => TerminalStatuses.Contains(status);

    /// <summary>No terminal y no silenciada/en mantenimiento: cuenta para KPIs de "alarmas activas".</summary>
    public static bool IsActive(AlarmStatus status) =>
        !TerminalStatuses.Contains(status) && status is not (AlarmStatus.SUPPRESSED or AlarmStatus.MAINTENANCE);
}
