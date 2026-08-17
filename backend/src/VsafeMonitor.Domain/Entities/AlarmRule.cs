using VsafeMonitor.Domain.Common;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Domain.Entities;

/// <summary>
/// Regla configurable que decide si un DeviceEvent (o una condicion de telemetria sintetizada
/// como evento) genera una Alarm. Soporta condiciones simples y compuestas (AND/OR), duracion
/// sostenida, repeticion dentro de una ventana, cooldown, cierre automatico, supresion durante
/// mantenimiento y alcance (cliente/sucursal/modelo/equipo/componente).
/// </summary>
public class AlarmRule : BaseEntity
{
    /// <summary>Codigo corto mostrado en el Centro de Alarmas (ej. "CPU-90-5MIN").</summary>
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public EventType TriggerEventType { get; set; }
    public string? ConditionDescription { get; set; }

    /// <summary>Umbral simple opcional (compatibilidad); las condiciones ricas van en ConditionsJson.</summary>
    public double? ThresholdValue { get; set; }

    /// <summary>Arbol de condiciones serializado (RuleConditionNode). Null = el TriggerEventType por si solo dispara.</summary>
    public string? ConditionsJson { get; set; }

    /// <summary>La condicion debe sostenerse ininterrumpidamente por N minutos antes de disparar (ej. CPU alto).</summary>
    public int? DurationMinutes { get; set; }

    /// <summary>El evento debe repetirse N veces dentro de RepetitionWindowMinutes (ej. 5 atascos en 24h).</summary>
    public int? RepetitionCount { get; set; }
    public int? RepetitionWindowMinutes { get; set; }

    /// <summary>Alternativa a TriggerEventType: dispara si el equipo no envia heartbeat por N minutos.</summary>
    public int? HeartbeatAbsenceMinutes { get; set; }

    /// <summary>Minutos de silencio tras disparar antes de permitir que la regla vuelva a disparar para el mismo equipo.</summary>
    public int? CooldownMinutes { get; set; }

    /// <summary>Si se define, una alarma RESOLVED de esta regla se cierra sola tras N minutos sin intervencion.</summary>
    public int? AutoCloseAfterMinutes { get; set; }

    /// <summary>Si el equipo esta en DeviceStatus.MAINTENANCE, la alarma se crea directamente en estado MAINTENANCE (silenciada).</summary>
    public bool SuppressDuringMaintenance { get; set; } = true;

    public Severity ResultingSeverity { get; set; }
    public AlarmPriority DefaultPriority { get; set; } = AlarmPriority.MEDIUM;
    public int SlaTargetMinutes { get; set; } = 480;
    public bool IsActive { get; set; } = true;
    public bool AutoCreateIncident { get; set; } = true;

    // Alcance: si un campo es null, la regla aplica a todos los valores de esa dimension.
    public Guid? ScopeClientId { get; set; }
    public Guid? ScopeBranchId { get; set; }
    public Guid? ScopeDeviceModelId { get; set; }
    public Guid? ScopeDeviceId { get; set; }
    public ComponentType? ScopeComponentType { get; set; }

    public ICollection<Alarm> Alarms { get; set; } = new List<Alarm>();
}
