using VsafeMonitor.Domain.Common;

namespace VsafeMonitor.Domain.Entities;

/// <summary>
/// Estado de evaluacion de una AlarmRule para un Device especifico. Persistido para sobrevivir
/// reinicios del API (a diferencia de un cache en memoria).
/// </summary>
public class RuleRuntimeState : BaseEntity
{
    public Guid AlarmRuleId { get; set; }
    public AlarmRule AlarmRule { get; set; } = default!;

    public Guid DeviceId { get; set; }
    public Device Device { get; set; } = default!;

    /// <summary>Desde cuando la condicion de la regla esta activa sin interrupcion (para DurationMinutes).</summary>
    public DateTimeOffset? ConditionActiveSince { get; set; }

    /// <summary>JSON con timestamps recientes de ocurrencias (para RepetitionCount/RepetitionWindowMinutes).</summary>
    public string? OccurrenceTimestampsJson { get; set; }

    /// <summary>Ultima vez que la regla efectivamente disparo una alarma (para CooldownMinutes).</summary>
    public DateTimeOffset? LastFiredAt { get; set; }
}
