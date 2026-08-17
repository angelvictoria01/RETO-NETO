using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VsafeMonitor.Domain.Entities;

namespace VsafeMonitor.Infrastructure.Persistence.Configurations;

public class AlarmRuleConfiguration : IEntityTypeConfiguration<AlarmRule>
{
    public void Configure(EntityTypeBuilder<AlarmRule> builder)
    {
        builder.ToTable("alarm_rules");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(60);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.TriggerEventType).HasConversion<string>().HasMaxLength(40);
        builder.Property(x => x.ResultingSeverity).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.DefaultPriority).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.ScopeComponentType).HasConversion<string>().HasMaxLength(40);
        builder.HasIndex(x => x.TriggerEventType);
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public class RuleRuntimeStateConfiguration : IEntityTypeConfiguration<RuleRuntimeState>
{
    public void Configure(EntityTypeBuilder<RuleRuntimeState> builder)
    {
        builder.ToTable("rule_runtime_states");
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.AlarmRule).WithMany().HasForeignKey(x => x.AlarmRuleId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Device).WithMany().HasForeignKey(x => x.DeviceId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.AlarmRuleId, x.DeviceId }).IsUnique();
    }
}
