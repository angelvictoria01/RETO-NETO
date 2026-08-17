using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VsafeMonitor.Domain.Entities;

namespace VsafeMonitor.Infrastructure.Persistence.Configurations;

public class RemoteActionConfiguration : IEntityTypeConfiguration<RemoteAction>
{
    public void Configure(EntityTypeBuilder<RemoteAction> builder)
    {
        builder.ToTable("remote_actions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ActionType).HasConversion<string>().HasMaxLength(40);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(x => x.Device).WithMany().HasForeignKey(x => x.DeviceId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Incident).WithMany(i => i.RemoteActions).HasForeignKey(x => x.IncidentId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(x => x.RequestedByUser).WithMany().HasForeignKey(x => x.RequestedByUserId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.DeviceId);
        builder.HasIndex(x => x.CorrelationId);
    }
}
