using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VsafeMonitor.Infrastructure.Persistence;

/// <summary>
/// Factory de disenio usada por las herramientas de EF Core (dotnet ef migrations/database update)
/// para no depender de ejecutar Program.cs (que tiene efectos de arranque como migrar/seed).
/// </summary>
public class VsafeDbContextFactory : IDesignTimeDbContextFactory<VsafeDbContext>
{
    public VsafeDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("VSAFE_DESIGNTIME_CONNECTION")
            ?? "Host=localhost;Port=5432;Database=vsafe_monitor;Username=vsafe;Password=vsafe_dev_password";

        var optionsBuilder = new DbContextOptionsBuilder<VsafeDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new VsafeDbContext(optionsBuilder.Options);
    }
}
