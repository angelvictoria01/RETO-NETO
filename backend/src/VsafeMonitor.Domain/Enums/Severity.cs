namespace VsafeMonitor.Domain.Enums;

/// <summary>
/// Severidad funcional. Mapea a color en el frontend: WARNING=amarillo, DEGRADED=naranja,
/// CRITICAL=rojo. NORMAL=verde se usa para resolución/cierre, no se levanta como alarma.
/// </summary>
public enum Severity
{
    NORMAL = 0,
    WARNING = 1,
    DEGRADED = 2,
    CRITICAL = 3
}
