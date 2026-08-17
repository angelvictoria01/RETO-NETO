using System.Globalization;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Domain.Rules;

namespace VsafeMonitor.Application.Rules;

/// <summary>Un evento reciente del equipo, usado para evaluar RECENT_EVENT_EXISTS.</summary>
public record RecentEventInfo(EventType EventType, DateTimeOffset OccurredAt);

public interface IRuleConditionEvaluator
{
    bool Evaluate(RuleConditionNode node, IReadOnlyDictionary<string, string> context, IReadOnlyCollection<RecentEventInfo> recentEvents);
}

/// <summary>
/// Evaluador puro de arboles de condiciones (sin acceso a base de datos ni reloj propio),
/// facilmente probado con contextos y listas de eventos recientes simuladas.
/// </summary>
public class RuleConditionEvaluator : IRuleConditionEvaluator
{
    public bool Evaluate(RuleConditionNode node, IReadOnlyDictionary<string, string> context, IReadOnlyCollection<RecentEventInfo> recentEvents)
    {
        return node.Type switch
        {
            RuleConditionType.AND => node.Children is { Count: > 0 } &&
                node.Children.All(c => Evaluate(c, context, recentEvents)),
            RuleConditionType.OR => node.Children is { Count: > 0 } &&
                node.Children.Any(c => Evaluate(c, context, recentEvents)),
            RuleConditionType.EQUALS => EvaluateEquals(node, context),
            RuleConditionType.NOT_EQUALS => !EvaluateEquals(node, context),
            RuleConditionType.GREATER_THAN => EvaluateNumeric(node, context, (v, t) => v > t),
            RuleConditionType.LESS_THAN => EvaluateNumeric(node, context, (v, t) => v < t),
            RuleConditionType.IN_RANGE => EvaluateRange(node, context),
            RuleConditionType.RECENT_EVENT_EXISTS => EvaluateRecentEvent(node, recentEvents),
            _ => false
        };
    }

    private static bool EvaluateEquals(RuleConditionNode node, IReadOnlyDictionary<string, string> context)
    {
        if (node.Field is null) return false;
        return context.TryGetValue(node.Field, out var actual) &&
               string.Equals(actual, node.Value, StringComparison.OrdinalIgnoreCase);
    }

    private static bool EvaluateNumeric(RuleConditionNode node, IReadOnlyDictionary<string, string> context, Func<double, double, bool> compare)
    {
        if (node.Field is null || node.Value is null) return false;
        if (!context.TryGetValue(node.Field, out var raw)) return false;
        if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var actual)) return false;
        if (!double.TryParse(node.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var threshold)) return false;
        return compare(actual, threshold);
    }

    private static bool EvaluateRange(RuleConditionNode node, IReadOnlyDictionary<string, string> context)
    {
        if (node.Field is null || !node.Min.HasValue || !node.Max.HasValue) return false;
        if (!context.TryGetValue(node.Field, out var raw)) return false;
        if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var actual)) return false;
        return actual >= node.Min.Value && actual <= node.Max.Value;
    }

    private static bool EvaluateRecentEvent(RuleConditionNode node, IReadOnlyCollection<RecentEventInfo> recentEvents)
    {
        if (node.Value is null) return false;
        if (!Enum.TryParse<EventType>(node.Value, ignoreCase: true, out var target)) return false;
        return recentEvents.Any(e => e.EventType == target);
    }
}
