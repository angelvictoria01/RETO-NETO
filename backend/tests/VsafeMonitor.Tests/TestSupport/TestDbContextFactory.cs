using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Tests.TestSupport;

public static class TestDbContextFactory
{
    /// <summary>Crea un VsafeDbContext con proveedor InMemory, base de datos unica por prueba.</summary>
    public static VsafeDbContext Create()
    {
        var options = new DbContextOptionsBuilder<VsafeDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VsafeDbContext(options);
    }
}
