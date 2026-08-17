using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Simulator.Models;

namespace VsafeMonitor.Simulator.Data;

public class SimulatorDbContext : DbContext
{
    public SimulatorDbContext(DbContextOptions<SimulatorDbContext> options) : base(options)
    {
    }

    public DbSet<SimulatedDevice> Devices => Set<SimulatedDevice>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SimulatedDevice>(e =>
        {
            e.ToTable("simulated_devices");
            e.HasKey(x => x.SerialNumber);
        });
    }
}
