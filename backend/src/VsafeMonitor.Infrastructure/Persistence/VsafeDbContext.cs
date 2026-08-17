using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Domain.Entities;

namespace VsafeMonitor.Infrastructure.Persistence;

public class VsafeDbContext : DbContext
{
    public VsafeDbContext(DbContextOptions<VsafeDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<DeviceModel> DeviceModels => Set<DeviceModel>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<Component> Components => Set<Component>();
    public DbSet<TelemetrySnapshot> TelemetrySnapshots => Set<TelemetrySnapshot>();
    public DbSet<DeviceEvent> DeviceEvents => Set<DeviceEvent>();
    public DbSet<AlarmRule> AlarmRules => Set<AlarmRule>();
    public DbSet<RuleRuntimeState> RuleRuntimeStates => Set<RuleRuntimeState>();
    public DbSet<Alarm> Alarms => Set<Alarm>();
    public DbSet<AlarmStateTransition> AlarmStateTransitions => Set<AlarmStateTransition>();
    public DbSet<Alert> Alerts => Set<Alert>();
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<IncidentAlarm> IncidentAlarms => Set<IncidentAlarm>();
    public DbSet<IncidentComment> IncidentComments => Set<IncidentComment>();
    public DbSet<IncidentEvidence> IncidentEvidenceItems => Set<IncidentEvidence>();
    public DbSet<SlaPause> SlaPauses => Set<SlaPause>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketPart> TicketParts => Set<TicketPart>();
    public DbSet<TicketEvidence> TicketEvidenceItems => Set<TicketEvidence>();
    public DbSet<RemoteAction> RemoteActions => Set<RemoteAction>();
    public DbSet<User> Users => Set<User>();
    public DbSet<AuditLogEntry> AuditLogEntries => Set<AuditLogEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VsafeDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
