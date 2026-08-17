using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Tests.TestSupport;

/// <summary>Crea el grafo minimo (cliente/sucursal/modelo/equipo/usuario) que las pruebas de integracion necesitan.</summary>
public static class TestEntityBuilder
{
    public static (Client Client, Branch Branch, DeviceModel Model, Device Device, User Monitorista) SeedBaseGraph(VsafeDbContext db)
    {
        var client = new Client { Name = "Cliente Prueba" };
        var branch = new Branch { Name = "Sucursal Prueba", City = "CDMX", State = "CDMX", ClientId = client.Id, Client = client };
        var model = new DeviceModel { Name = "VSAFE Cash 400", Category = DeviceCategory.CASH_RECYCLER };
        var device = new Device
        {
            SerialNumber = "VSF-TEST-0001",
            Name = "Equipo de prueba",
            ClientId = client.Id,
            Client = client,
            BranchId = branch.Id,
            Branch = branch,
            DeviceModelId = model.Id,
            DeviceModel = model,
            Status = DeviceStatus.ONLINE,
            IsOnline = true,
            SimulatedIpAddress = "10.0.0.1"
        };
        var monitorista = new User { Email = "monitorista@test.local", PasswordHash = "x", FullName = "Monitorista Prueba", Role = UserRole.MONITORISTA };

        db.Clients.Add(client);
        db.Branches.Add(branch);
        db.DeviceModels.Add(model);
        db.Devices.Add(device);
        db.Users.Add(monitorista);
        db.SaveChanges();

        return (client, branch, model, device, monitorista);
    }

    public static AlarmRule BillJamRule(bool autoCreateIncident = true, int? cooldownMinutes = null, int? repetitionCount = null, int? repetitionWindowMinutes = null) => new()
    {
        Code = "TEST-BILL-JAM",
        Name = "Atasco de billetes (prueba)",
        TriggerEventType = EventType.BILL_JAM,
        ResultingSeverity = Severity.CRITICAL,
        DefaultPriority = AlarmPriority.HIGH,
        SlaTargetMinutes = 30,
        CooldownMinutes = cooldownMinutes,
        RepetitionCount = repetitionCount,
        RepetitionWindowMinutes = repetitionWindowMinutes,
        AutoCreateIncident = autoCreateIncident,
        IsActive = true
    };
}
