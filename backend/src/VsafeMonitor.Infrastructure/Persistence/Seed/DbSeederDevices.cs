using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;

namespace VsafeMonitor.Infrastructure.Persistence.Seed;

public static partial class DbSeeder
{
    private static readonly DeviceStatus[] AllStatuses =
    {
        DeviceStatus.ONLINE, DeviceStatus.ONLINE_WITH_WARNING, DeviceStatus.DEGRADED,
        DeviceStatus.PARTIAL_SERVICE, DeviceStatus.OUT_OF_SERVICE, DeviceStatus.OFFLINE,
        DeviceStatus.MAINTENANCE, DeviceStatus.SECURITY_LOCK, DeviceStatus.WAITING_FOR_PART,
        DeviceStatus.RETIRED, DeviceStatus.UNKNOWN
    };

    private static List<Device> SeedDevices(List<Client> clients, List<Branch> branches, List<DeviceModel> models)
    {
        var devices = new List<Device>();
        var now = DateTimeOffset.UtcNow;
        int serial = 1;

        for (int b = 0; b < branches.Count; b++)
        {
            var branch = branches[b];
            for (int k = 0; k < 3; k++)
            {
                var model = models[(b * 3 + k) % models.Count];
                DeviceStatus status = serial <= AllStatuses.Length ? AllStatuses[serial - 1] : PickWeightedStatus();
                bool isOnline = status is not (DeviceStatus.OFFLINE or DeviceStatus.RETIRED or DeviceStatus.UNKNOWN);

                double cpu = Rng.Next(15, 60);
                double mem = Rng.Next(25, 70);
                double disk = Rng.Next(20, 65);
                if (status == DeviceStatus.DEGRADED) { cpu = Rng.Next(80, 95); mem = Rng.Next(75, 92); }
                if (status == DeviceStatus.ONLINE_WITH_WARNING) { disk = Rng.Next(85, 93); }

                var device = new Device
                {
                    SerialNumber = $"VSF-{serial:D4}",
                    Name = $"{model.Name} #{serial:D2} - {branch.Name}",
                    ClientId = branch.ClientId,
                    Client = branch.Client,
                    BranchId = branch.Id,
                    Branch = branch,
                    DeviceModelId = model.Id,
                    DeviceModel = model,
                    Status = status,
                    IsOnline = isOnline,
                    FirmwareVersion = $"1.{Rng.Next(0, 9)}.{Rng.Next(0, 20)}",
                    SimulatedIpAddress = $"10.{b + 10}.{k + 1}.{Rng.Next(2, 250)}",
                    InstalledAt = now.AddDays(-Rng.Next(30, 720)),
                    LastHeartbeatAt = isOnline ? now.AddSeconds(-Rng.Next(1, 60)) : now.AddHours(-Rng.Next(2, 96)),
                    LastTelemetryAt = isOnline ? now.AddSeconds(-Rng.Next(1, 60)) : now.AddHours(-Rng.Next(2, 96)),
                    LastCpuPercent = cpu,
                    LastMemoryPercent = mem,
                    LastDiskPercent = disk
                };

                device.HealthScore = Application.Common.HealthScoreCalculator.Calculate(
                    isOnline,
                    status == DeviceStatus.OUT_OF_SERVICE ? 1 : 0,
                    status == DeviceStatus.DEGRADED ? 1 : 0,
                    status == DeviceStatus.ONLINE_WITH_WARNING ? 1 : 0,
                    cpu, mem, disk);

                // Un par de equipos con mantenimiento vencido para demostrar la regla R14-MAINTENANCE-OVERDUE.
                if (serial is 9 or 20)
                {
                    device.LastMaintenanceAt = now.AddDays(-200);
                    device.NextMaintenanceDueAt = now.AddDays(-Rng.Next(3, 15));
                }
                else
                {
                    device.LastMaintenanceAt = now.AddDays(-Rng.Next(10, 150));
                    device.NextMaintenanceDueAt = device.LastMaintenanceAt.Value.AddDays(180);
                }

                devices.Add(device);
                serial++;
            }
        }

        return devices;
    }

    private static DeviceStatus PickWeightedStatus()
    {
        var weighted = new[]
        {
            DeviceStatus.ONLINE, DeviceStatus.ONLINE, DeviceStatus.ONLINE, DeviceStatus.ONLINE,
            DeviceStatus.ONLINE, DeviceStatus.ONLINE, DeviceStatus.ONLINE_WITH_WARNING,
            DeviceStatus.ONLINE_WITH_WARNING, DeviceStatus.DEGRADED, DeviceStatus.MAINTENANCE
        };
        return weighted[Rng.Next(weighted.Length)];
    }

    private static List<Component> SeedComponents(List<Device> devices)
    {
        var components = new List<Component>();
        var now = DateTimeOffset.UtcNow;

        foreach (var device in devices)
        {
            components.Add(NewComponent(device, ComponentType.CPU, "CPU Principal", device.LastCpuPercent, now));
            components.Add(NewComponent(device, ComponentType.MEMORY, "Memoria RAM", device.LastMemoryPercent, now));
            components.Add(NewComponent(device, ComponentType.DISK, "Almacenamiento", device.LastDiskPercent, now));
            components.Add(new Component { DeviceId = device.Id, Type = ComponentType.NETWORK_INTERFACE, Name = "Interfaz de Red", Status = device.IsOnline ? ComponentStatus.NORMAL : ComponentStatus.CRITICAL, LastValue = device.IsOnline ? "Conectado" : "Sin senal", LastUpdatedAt = now });
            components.Add(new Component { DeviceId = device.Id, Type = ComponentType.POWER_SUPPLY, Name = "Fuente de Poder", Status = ComponentStatus.NORMAL, LastValue = "OK", LastUpdatedAt = now });

            switch (device.DeviceModel.Category)
            {
                case DeviceCategory.CASH_RECYCLER:
                    components.Add(new Component { DeviceId = device.Id, Type = ComponentType.CASH_RECYCLER_MODULE, Name = "Modulo Reciclador", Status = ComponentStatus.NORMAL, LastValue = "OK", LastUpdatedAt = now });
                    components.Add(new Component { DeviceId = device.Id, Type = ComponentType.CASSETTE, Name = "Casete 1 (MXN 500)", Status = ComponentStatus.NORMAL, LastValue = $"{Rng.Next(20, 90)}%", LastUpdatedAt = now });
                    components.Add(new Component { DeviceId = device.Id, Type = ComponentType.CASSETTE, Name = "Casete 2 (MXN 200)", Status = ComponentStatus.NORMAL, LastValue = $"{Rng.Next(20, 90)}%", LastUpdatedAt = now });
                    break;
                case DeviceCategory.VAULT:
                    components.Add(new Component { DeviceId = device.Id, Type = ComponentType.DOOR_SENSOR, Name = "Sensor de Puerta", Status = ComponentStatus.NORMAL, LastValue = "Cerrada", LastUpdatedAt = now });
                    components.Add(new Component { DeviceId = device.Id, Type = ComponentType.VAULT_SENSOR, Name = "Sensor de Boveda", Status = ComponentStatus.NORMAL, LastValue = "Cerrada", LastUpdatedAt = now });
                    components.Add(new Component { DeviceId = device.Id, Type = ComponentType.VIBRATION_SENSOR, Name = "Sensor de Vibracion", Status = ComponentStatus.NORMAL, LastValue = "Normal", LastUpdatedAt = now });
                    components.Add(new Component { DeviceId = device.Id, Type = ComponentType.TEMPERATURE_SENSOR, Name = "Sensor de Temperatura", Status = ComponentStatus.NORMAL, LastValue = $"{Rng.Next(18, 28)}C", LastUpdatedAt = now });
                    break;
                case DeviceCategory.KIOSK:
                    components.Add(new Component { DeviceId = device.Id, Type = ComponentType.PRINTER, Name = "Impresora de Recibos", Status = ComponentStatus.NORMAL, LastValue = "OK", LastUpdatedAt = now });
                    components.Add(new Component { DeviceId = device.Id, Type = ComponentType.CARD_READER, Name = "Lector de Tarjeta", Status = ComponentStatus.NORMAL, LastValue = "OK", LastUpdatedAt = now });
                    components.Add(new Component { DeviceId = device.Id, Type = ComponentType.TOUCH_SCREEN, Name = "Pantalla Tactil", Status = ComponentStatus.NORMAL, LastValue = "OK", LastUpdatedAt = now });
                    break;
                case DeviceCategory.DEPOSITOR:
                    components.Add(new Component { DeviceId = device.Id, Type = ComponentType.PRINTER, Name = "Impresora de Recibos", Status = ComponentStatus.NORMAL, LastValue = "OK", LastUpdatedAt = now });
                    components.Add(new Component { DeviceId = device.Id, Type = ComponentType.CASSETTE, Name = "Casete de Deposito", Status = ComponentStatus.NORMAL, LastValue = $"{Rng.Next(10, 60)}%", LastUpdatedAt = now });
                    break;
                default:
                    components.Add(new Component { DeviceId = device.Id, Type = ComponentType.DOOR_SENSOR, Name = "Sensor de Puerta", Status = ComponentStatus.NORMAL, LastValue = "Cerrada", LastUpdatedAt = now });
                    break;
            }
        }

        return components;
    }

    private static Component NewComponent(Device device, ComponentType type, string name, double? value, DateTimeOffset now)
    {
        var status = value switch
        {
            >= 90 => ComponentStatus.CRITICAL,
            >= 80 => ComponentStatus.DEGRADED,
            >= 70 => ComponentStatus.WARNING,
            _ => ComponentStatus.NORMAL
        };
        return new Component { DeviceId = device.Id, Type = type, Name = name, Status = status, LastValue = $"{value:F0}%", LastUpdatedAt = now };
    }

    private static List<TelemetrySnapshot> SeedTelemetryHistory(List<Device> devices)
    {
        var snapshots = new List<TelemetrySnapshot>();
        var now = DateTimeOffset.UtcNow;

        foreach (var device in devices)
        {
            if (device.Status is DeviceStatus.RETIRED or DeviceStatus.WAITING_FOR_PART) continue;

            double baseCpu = device.LastCpuPercent ?? 30;
            double baseMem = device.LastMemoryPercent ?? 40;
            double baseDisk = device.LastDiskPercent ?? 35;

            for (int h = 24; h >= 1; h--)
            {
                snapshots.Add(new TelemetrySnapshot
                {
                    DeviceId = device.Id,
                    Timestamp = now.AddHours(-h),
                    CpuPercent = Math.Clamp(baseCpu + Rng.Next(-10, 10), 5, 99),
                    MemoryPercent = Math.Clamp(baseMem + Rng.Next(-10, 10), 5, 99),
                    DiskPercent = Math.Clamp(baseDisk + Rng.Next(-3, 3), 5, 99)
                });
            }
        }

        return snapshots;
    }
}
