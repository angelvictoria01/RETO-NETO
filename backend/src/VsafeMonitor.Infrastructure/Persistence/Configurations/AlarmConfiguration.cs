using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VsafeMonitor.Domain.Entities;

namespace VsafeMonitor.Infrastructure.Persistence.Configurations;

public class AlarmConfiguration : IEntityTypeConfiguration<Alarm>
{
    public void Configure(EntityTypeBuilder<Alarm> builder)
    {
        builder.ToTable("alarms");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(60);
        builder.Property(x => x.Severity).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.Priority).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(x => x.Message).IsRequired().HasMaxLength(500);

        builder.HasOne(x => x.Device).WithMany().HasForeignKey(x => x.DeviceId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.AlarmRule).WithMany(r => r.Alarms).HasForeignKey(x => x.AlarmRuleId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.DeviceEvent).WithMany().HasForeignKey(x => x.DeviceEventId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Component).WithMany().HasForeignKey(x => x.ComponentId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(x => x.AssignedToUser).WithMany().HasForeignKey(x => x.AssignedToUserId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(x => x.AcknowledgedByUser).WithMany().HasForeignKey(x => x.AcknowledgedByUserId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(x => x.DuplicateOfAlarm).WithMany().HasForeignKey(x => x.DuplicateOfAlarmId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.DeviceId);
        builder.HasIndex(x => x.CorrelationId);
    }
}

public class AlarmStateTransitionConfiguration : IEntityTypeConfiguration<AlarmStateTransition>
{
    public void Configure(EntityTypeBuilder<AlarmStateTransition> builder)
    {
        builder.ToTable("alarm_state_transitions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FromStatus).HasConversion<string>().HasMaxLength(30);
        builder.Property(x => x.ToStatus).HasConversion<string>().HasMaxLength(30);
        builder.Property(x => x.Comment).HasMaxLength(1000);
        builder.Property(x => x.Reason).HasMaxLength(500);

        builder.HasOne(x => x.Alarm).WithMany(a => a.Transitions).HasForeignKey(x => x.AlarmId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.PerformedByUser).WithMany().HasForeignKey(x => x.PerformedByUserId).OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => x.AlarmId);
    }
}
