using VsafeMonitor.Domain.Common;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Domain.Entities;

/// <summary>Notificacion dirigida a una persona a raiz de una Alarm. No es la alarma en si.</summary>
public class Alert : BaseEntity
{
    public Guid AlarmId { get; set; }
    public Alarm Alarm { get; set; } = default!;

    public Guid RecipientUserId { get; set; }
    public User RecipientUser { get; set; } = default!;

    public AlertChannel Channel { get; set; } = AlertChannel.IN_APP;
    public DateTimeOffset SentAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ReadAt { get; set; }

    public Guid CorrelationId { get; set; }
}
