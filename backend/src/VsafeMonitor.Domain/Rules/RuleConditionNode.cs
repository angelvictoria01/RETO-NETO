using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Domain.Rules;

/// <summary>
/// Nodo de un arbol de condiciones de AlarmRule (serializado a JSON en AlarmRule.ConditionsJson).
/// Field referencia una clave del contexto de evaluacion (ej. "cpuPercent", "eventType",
/// "componentStatus"). AND/OR combinan Children. RECENT_EVENT_EXISTS verifica presencia de un
/// EventType (en Value) entre los eventos recientes del equipo dentro de la ventana de la regla.
/// </summary>
public class RuleConditionNode
{
    public RuleConditionType Type { get; set; }
    public string? Field { get; set; }
    public string? Value { get; set; }
    public double? Min { get; set; }
    public double? Max { get; set; }
    public List<RuleConditionNode>? Children { get; set; }
}
