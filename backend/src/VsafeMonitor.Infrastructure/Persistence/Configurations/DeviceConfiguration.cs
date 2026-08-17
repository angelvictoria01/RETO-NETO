using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VsafeMonitor.Domain.Entities;

namespace VsafeMonitor.Infrastructure.Persistence.Configurations;

public class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.ToTable("devices");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.SerialNumber).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(x => x.FirmwareVersion).HasMaxLength(30);
        builder.Property(x => x.SimulatedIpAddress).HasMaxLength(45);

        builder.HasIndex(x => x.SerialNumber).IsUnique();
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.IsOnline);

        builder.HasOne(x => x.Client).WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Branch).WithMany(b => b.Devices).HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.DeviceModel).WithMany(m => m.Devices).HasForeignKey(x => x.DeviceModelId).OnDelete(DeleteBehavior.Restrict);
    }
}
