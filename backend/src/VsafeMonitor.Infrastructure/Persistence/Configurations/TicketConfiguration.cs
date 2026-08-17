using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VsafeMonitor.Domain.Entities;

namespace VsafeMonitor.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("tickets");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TicketNumber).IsRequired().HasMaxLength(30);
        builder.Property(x => x.Subject).IsRequired().HasMaxLength(300);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.Priority).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.ServiceType).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(x => x.Incident).WithMany(i => i.Tickets).HasForeignKey(x => x.IncidentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.AssignedToUser).WithMany().HasForeignKey(x => x.AssignedToUserId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.TicketNumber).IsUnique();
    }
}

public class TicketPartConfiguration : IEntityTypeConfiguration<TicketPart>
{
    public void Configure(EntityTypeBuilder<TicketPart> builder)
    {
        builder.ToTable("ticket_parts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.PartName).IsRequired().HasMaxLength(200);

        builder.HasOne(x => x.Ticket).WithMany(t => t.Parts).HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class TicketEvidenceConfiguration : IEntityTypeConfiguration<TicketEvidence>
{
    public void Configure(EntityTypeBuilder<TicketEvidence> builder)
    {
        builder.ToTable("ticket_evidence");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description).IsRequired().HasMaxLength(500);
        builder.Property(x => x.Url).HasMaxLength(500);

        builder.HasOne(x => x.Ticket).WithMany(t => t.EvidenceItems).HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.UploadedByUser).WithMany().HasForeignKey(x => x.UploadedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
