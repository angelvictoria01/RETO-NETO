using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Simulator.Models;

namespace VsafeMonitor.Simulator.Data;

public static class DeviceRosterInitializer
{
    private static readonly Random Rng = new();

    public static async Task EnsureSeededAsync(SimulatorDbContext db, int deviceCount, CancellationToken ct = default)
    {
        await db.Database.EnsureCreatedAsync(ct);

        if (await db.Devices.AnyAsync(ct)) return;

        for (int i = 1; i <= deviceCount; i++)
        {
            var category = DeviceCatalog.CategoryForSerial(i);
            db.Devices.Add(new SimulatedDevice
            {
                SerialNumber = $"VSF-{i:D4}",
                Name = $"{DeviceCatalog.ModelNameForSerial(i)} #{i:D2}",
                Category = category,
                BaselineCpu = Rng.Next(20, 55),
                BaselineMemory = Rng.Next(30, 60),
                BaselineDisk = Rng.Next(25, 55)
            });
        }

        await db.SaveChangesAsync(ct);
    }
}
