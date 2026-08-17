using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Domain.Rules;

namespace VsafeMonitor.Infrastructure.Persistence.Seed;

/// <summary>Datos de demostracion: clientes, sucursales, modelos, equipos, usuarios, reglas,
/// telemetria historica, alarmas/incidentes/tickets de ejemplo. Idempotente.</summary>
public static partial class DbSeeder
{
    private static readonly Random Rng = new(42);
    public const string DemoPassword = "Vsafe2026!";

    public static async Task SeedAsync(VsafeDbContext db, CancellationToken ct = default)
    {
        if (await db.Clients.AnyAsync(ct)) return;

        var clients = SeedClients();
        db.Clients.AddRange(clients);

        var branches = SeedBranches(clients);
        db.Branches.AddRange(branches);

        var models = SeedDeviceModels();
        db.DeviceModels.AddRange(models);

        var users = SeedUsers(clients);
        db.Users.AddRange(users);

        var rules = SeedAlarmRules();
        db.AlarmRules.AddRange(rules);

        await db.SaveChangesAsync(ct);

        var devices = SeedDevices(clients, branches, models);
        db.Devices.AddRange(devices);
        await db.SaveChangesAsync(ct);

        var components = SeedComponents(devices);
        db.Components.AddRange(components);

        var telemetry = SeedTelemetryHistory(devices);
        db.TelemetrySnapshots.AddRange(telemetry);
        await db.SaveChangesAsync(ct);

        await SeedOperationalDataAsync(db, devices, users, rules, ct);
    }

    private static List<Client> SeedClients() => new()
    {
        new Client { Name = "Banco Azteca Financiero", TaxId = "BAF-990101-XX1", ContactName = "Laura Mendoza", ContactEmail = "laura.mendoza@bancoazteca-demo.mx" },
        new Client { Name = "Grupo Comercial Sureste", TaxId = "GCS-020304-XX2", ContactName = "Roberto Cantu", ContactEmail = "roberto.cantu@gcsureste-demo.mx" },
        new Client { Name = "Retail Express MX", TaxId = "REX-150607-XX3", ContactName = "Fernanda Ibarra", ContactEmail = "fernanda.ibarra@retailexpress-demo.mx" }
    };

    private static List<Branch> SeedBranches(List<Client> clients)
    {
        var data = new (string Name, string City, string State)[]
        {
            ("Sucursal Reforma", "Ciudad de Mexico", "CDMX"),
            ("Sucursal Polanco", "Ciudad de Mexico", "CDMX"),
            ("Sucursal Santa Fe", "Ciudad de Mexico", "CDMX"),
            ("Sucursal Guadalajara Centro", "Guadalajara", "Jalisco"),
            ("Sucursal Monterrey Valle", "Monterrey", "Nuevo Leon"),
            ("Sucursal Monterrey San Pedro", "San Pedro Garza Garcia", "Nuevo Leon"),
            ("Sucursal Puebla Angelopolis", "Puebla", "Puebla"),
            ("Sucursal Merida Norte", "Merida", "Yucatan"),
            ("Sucursal Tijuana Rio", "Tijuana", "Baja California"),
            ("Sucursal Queretaro Juriquilla", "Queretaro", "Queretaro")
        };

        var clientAssignment = new[] { 0, 0, 0, 0, 1, 1, 1, 2, 2, 2 };
        var branches = new List<Branch>();
        for (int i = 0; i < data.Length; i++)
        {
            branches.Add(new Branch
            {
                Name = data[i].Name,
                City = data[i].City,
                State = data[i].State,
                Address = $"Av. Demo {100 + i}, {data[i].City}",
                ClientId = clients[clientAssignment[i]].Id,
                Client = clients[clientAssignment[i]],
                OperatingHourStart = 7,
                OperatingHourEnd = 22
            });
        }
        return branches;
    }

    private static List<DeviceModel> SeedDeviceModels() => new()
    {
        new DeviceModel { Name = "VSAFE Cash 200", Category = DeviceCategory.SMART_SAFE, Description = "Caja inteligente compacta para punto de venta." },
        new DeviceModel { Name = "VSAFE Cash 400", Category = DeviceCategory.CASH_RECYCLER, Description = "Reciclador de efectivo multi-denominacion." },
        new DeviceModel { Name = "VSAFE Vault FJ01", Category = DeviceCategory.VAULT, Description = "Boveda inteligente con sensores de seguridad." },
        new DeviceModel { Name = "VSAFE Kiosk 21", Category = DeviceCategory.KIOSK, Description = "Kiosco de autoservicio para pagos y consultas." },
        new DeviceModel { Name = "VSAFE PayHub S300", Category = DeviceCategory.DEPOSITOR, Description = "Depositador de efectivo para autoservicio." }
    };

    private static List<User> SeedUsers(List<Client> clients)
    {
        string hash = BCrypt.Net.BCrypt.HashPassword(DemoPassword);
        return new List<User>
        {
            new User { Email = "admin@vsafe.demo", PasswordHash = hash, FullName = "Ana Administrador", Role = UserRole.ADMIN },
            new User { Email = "monitorista@vsafe.demo", PasswordHash = hash, FullName = "Marco Monitorista", Role = UserRole.MONITORISTA },
            new User { Email = "soporte@vsafe.demo", PasswordHash = hash, FullName = "Sofia Soporte", Role = UserRole.SOPORTE },
            new User { Email = "supervisor@vsafe.demo", PasswordHash = hash, FullName = "Sergio Supervisor", Role = UserRole.SUPERVISOR },
            new User { Email = "direccion@vsafe.demo", PasswordHash = hash, FullName = "Diana Direccion", Role = UserRole.DIRECCION },
            new User { Email = "cliente@vsafe.demo", PasswordHash = hash, FullName = "Carlos Cliente", Role = UserRole.CLIENTE, ClientId = clients[0].Id, Client = clients[0] }
        };
    }

    /// <summary>
    /// Catalogo de reglas de demostracion. Las primeras 14 corresponden exactamente a las reglas
    /// iniciales solicitadas; las siguientes son extras de continuidad con el catalogo de fallas
    /// del simulador (no obligatorias, pero mantienen cobertura de los 20 tipos de evento base).
    /// </summary>
    private static List<AlarmRule> SeedAlarmRules()
    {
        var rules = new List<AlarmRule>
        {
            // 1. Equipo sin heartbeat durante 5 minutos.
            new AlarmRule
            {
                Code = "R01-OFFLINE-5MIN", Name = "Equipo sin heartbeat 5 min", TriggerEventType = EventType.DEVICE_OFFLINE,
                ConditionDescription = "Ausencia de heartbeat por 5 minutos", HeartbeatAbsenceMinutes = 5,
                ResultingSeverity = Severity.CRITICAL, DefaultPriority = AlarmPriority.CRITICAL, SlaTargetMinutes = 30,
                CooldownMinutes = 15, AutoCreateIncident = true, IsActive = true
            },
            // 2. CPU > 90% durante 5 minutos.
            new AlarmRule
            {
                Code = "R02-CPU-90-5MIN", Name = "CPU elevada sostenida", TriggerEventType = EventType.HIGH_CPU,
                ConditionDescription = "CPU > 90% sostenido por 5 minutos",
                ConditionsJson = RuleConditionSerializer.Serialize(new RuleConditionNode { Type = RuleConditionType.GREATER_THAN, Field = "cpuPercent", Value = "90" }),
                ThresholdValue = 90, DurationMinutes = 5,
                ResultingSeverity = Severity.WARNING, DefaultPriority = AlarmPriority.MEDIUM, SlaTargetMinutes = 480,
                CooldownMinutes = 60, AutoCreateIncident = false, IsActive = true
            },
            // 3. Disco > 90%.
            new AlarmRule
            {
                Code = "R03-DISK-90", Name = "Disco casi lleno", TriggerEventType = EventType.DISK_ALMOST_FULL,
                ConditionDescription = "Disco > 90%",
                ConditionsJson = RuleConditionSerializer.Serialize(new RuleConditionNode { Type = RuleConditionType.GREATER_THAN, Field = "diskPercent", Value = "90" }),
                ThresholdValue = 90,
                ResultingSeverity = Severity.WARNING, DefaultPriority = AlarmPriority.MEDIUM, SlaTargetMinutes = 480,
                CooldownMinutes = 60, AutoCreateIncident = false, IsActive = true
            },
            // 4. Aplicacion detenida.
            new AlarmRule
            {
                Code = "R04-APP-STOPPED", Name = "Aplicacion detenida", TriggerEventType = EventType.APPLICATION_STOPPED,
                ConditionDescription = "El proceso principal no responde",
                ResultingSeverity = Severity.CRITICAL, DefaultPriority = AlarmPriority.CRITICAL, SlaTargetMinutes = 30,
                CooldownMinutes = 15, AutoCreateIncident = true, IsActive = true
            },
            // 5. Impresora sin papel.
            new AlarmRule
            {
                Code = "R05-PRINTER-NOPAPER", Name = "Impresora sin papel", TriggerEventType = EventType.PRINTER_OUT_OF_PAPER,
                ConditionDescription = "Sensor de papel indica vacio",
                ResultingSeverity = Severity.WARNING, DefaultPriority = AlarmPriority.LOW, SlaTargetMinutes = 480,
                CooldownMinutes = 60, AutoCreateIncident = false, IsActive = true
            },
            // 6. Impresora atascada.
            new AlarmRule
            {
                Code = "R06-PRINTER-JAM", Name = "Impresora atascada", TriggerEventType = EventType.PRINTER_JAM,
                ConditionDescription = "Atasco detectado en modulo de impresion",
                ResultingSeverity = Severity.DEGRADED, DefaultPriority = AlarmPriority.MEDIUM, SlaTargetMinutes = 120,
                CooldownMinutes = 30, AutoCreateIncident = true, IsActive = true
            },
            // 7. Atasco de billetes (regla principal del flujo demostrable).
            new AlarmRule
            {
                Code = "R07-BILL-JAM", Name = "Atasco de billetes", TriggerEventType = EventType.BILL_JAM,
                ConditionDescription = "Atasco de billetes en el transporte",
                ResultingSeverity = Severity.CRITICAL, DefaultPriority = AlarmPriority.HIGH, SlaTargetMinutes = 30,
                CooldownMinutes = 10, AutoCreateIncident = true, IsActive = true
            },
            // 8. 5 atascos de billete en 24 horas (escalamiento por repeticion).
            new AlarmRule
            {
                Code = "R08-BILL-JAM-REPEAT", Name = "Atascos de billete recurrentes", TriggerEventType = EventType.BILL_JAM,
                ConditionDescription = "5 atascos de billete dentro de 24 horas", RepetitionCount = 5, RepetitionWindowMinutes = 1440,
                ResultingSeverity = Severity.CRITICAL, DefaultPriority = AlarmPriority.CRITICAL, SlaTargetMinutes = 15,
                CooldownMinutes = 1440, AutoCreateIncident = true, IsActive = true
            },
            // 9. Casete >= 90% de capacidad.
            new AlarmRule
            {
                Code = "R09-CASSETTE-90", Name = "Casete cerca de capacidad maxima", TriggerEventType = EventType.CASSETTE_ALMOST_FULL,
                ConditionDescription = "Capacidad de casete >= 90%", ThresholdValue = 90,
                ResultingSeverity = Severity.WARNING, DefaultPriority = AlarmPriority.LOW, SlaTargetMinutes = 480,
                CooldownMinutes = 60, AutoCreateIncident = false, IsActive = true
            },
            // 10. Casete lleno.
            new AlarmRule
            {
                Code = "R10-CASSETTE-FULL", Name = "Casete lleno", TriggerEventType = EventType.CASSETTE_FULL,
                ConditionDescription = "Casete lleno, requiere atencion", ThresholdValue = 100,
                ResultingSeverity = Severity.DEGRADED, DefaultPriority = AlarmPriority.MEDIUM, SlaTargetMinutes = 120,
                CooldownMinutes = 30, AutoCreateIncident = true, IsActive = true
            },
            // 11. Puerta abierta fuera de horario.
            new AlarmRule
            {
                Code = "R11-DOOR-AFTERHOURS", Name = "Puerta abierta fuera de horario", TriggerEventType = EventType.DOOR_OPEN,
                ConditionDescription = "Puerta abierta fuera del horario operativo de la sucursal",
                ConditionsJson = RuleConditionSerializer.Serialize(new RuleConditionNode { Type = RuleConditionType.EQUALS, Field = "afterHours", Value = "1" }),
                ResultingSeverity = Severity.WARNING, DefaultPriority = AlarmPriority.MEDIUM, SlaTargetMinutes = 60,
                CooldownMinutes = 30, AutoCreateIncident = true, IsActive = true
            },
            // 12. Boveda abierta fuera de horario.
            new AlarmRule
            {
                Code = "R12-VAULT-AFTERHOURS", Name = "Boveda abierta fuera de horario", TriggerEventType = EventType.VAULT_OPEN_AFTER_HOURS,
                ConditionDescription = "Boveda abierta fuera del horario operativo",
                ResultingSeverity = Severity.CRITICAL, DefaultPriority = AlarmPriority.CRITICAL, SlaTargetMinutes = 15,
                CooldownMinutes = 15, AutoCreateIncident = true, IsActive = true
            },
            // 13. Vibracion + temperatura extrema + perdida de energia (posible ataque fisico combinado).
            new AlarmRule
            {
                Code = "R13-ATTACK-COMBO", Name = "Posible ataque fisico (combinado)", TriggerEventType = EventType.POWER_LOSS,
                ConditionDescription = "Vibracion anormal + temperatura extrema + perdida de energia en la misma ventana",
                ConditionsJson = RuleConditionSerializer.Serialize(new RuleConditionNode
                {
                    Type = RuleConditionType.AND,
                    Children = new List<RuleConditionNode>
                    {
                        new() { Type = RuleConditionType.RECENT_EVENT_EXISTS, Value = nameof(EventType.ABNORMAL_VIBRATION) },
                        new() { Type = RuleConditionType.RECENT_EVENT_EXISTS, Value = nameof(EventType.EXTREME_TEMPERATURE) }
                    }
                }),
                RepetitionWindowMinutes = 10,
                ResultingSeverity = Severity.CRITICAL, DefaultPriority = AlarmPriority.CRITICAL, SlaTargetMinutes = 10,
                CooldownMinutes = 60, AutoCreateIncident = true, IsActive = true
            },
            // 14. Mantenimiento vencido.
            new AlarmRule
            {
                Code = "R14-MAINTENANCE-OVERDUE", Name = "Mantenimiento vencido", TriggerEventType = EventType.MAINTENANCE_OVERDUE,
                ConditionDescription = "Fecha limite de mantenimiento preventivo superada",
                ResultingSeverity = Severity.WARNING, DefaultPriority = AlarmPriority.MEDIUM, SlaTargetMinutes = 1440,
                CooldownMinutes = 1440, AutoCreateIncident = true, IsActive = true
            },

            // --- Extras de continuidad (no forman parte de las 14 obligatorias) ---
            new AlarmRule
            {
                Code = "R15-POWER-LOSS", Name = "Perdida de energia", TriggerEventType = EventType.POWER_LOSS,
                ConditionDescription = "Perdida de energia electrica principal (evento aislado)",
                ResultingSeverity = Severity.WARNING, DefaultPriority = AlarmPriority.MEDIUM, SlaTargetMinutes = 480,
                CooldownMinutes = 60, AutoCreateIncident = false, IsActive = true
            },
            new AlarmRule
            {
                Code = "R16-VIBRATION", Name = "Vibracion anormal", TriggerEventType = EventType.ABNORMAL_VIBRATION,
                ConditionDescription = "Vibracion fuera de rango normal (evento aislado)",
                ResultingSeverity = Severity.DEGRADED, DefaultPriority = AlarmPriority.MEDIUM, SlaTargetMinutes = 240,
                CooldownMinutes = 60, AutoCreateIncident = false, IsActive = true
            },
            new AlarmRule
            {
                Code = "R17-TEMPERATURE", Name = "Temperatura extrema", TriggerEventType = EventType.EXTREME_TEMPERATURE,
                ConditionDescription = "Temperatura interna fuera de rango (evento aislado)",
                ResultingSeverity = Severity.DEGRADED, DefaultPriority = AlarmPriority.MEDIUM, SlaTargetMinutes = 240,
                CooldownMinutes = 60, AutoCreateIncident = false, IsActive = true
            },
            new AlarmRule
            {
                Code = "R18-RECYCLER-DISC", Name = "Reciclador desconectado", TriggerEventType = EventType.RECYCLER_DISCONNECTED,
                ConditionDescription = "Modulo reciclador no responde",
                ResultingSeverity = Severity.CRITICAL, DefaultPriority = AlarmPriority.HIGH, SlaTargetMinutes = 30,
                CooldownMinutes = 15, AutoCreateIncident = true, IsActive = true
            },
            new AlarmRule
            {
                Code = "R19-DENOMINATION", Name = "Denominacion agotada", TriggerEventType = EventType.DENOMINATION_DEPLETED,
                ConditionDescription = "Denominacion agotada en dispensado",
                ResultingSeverity = Severity.DEGRADED, DefaultPriority = AlarmPriority.MEDIUM, SlaTargetMinutes = 120,
                CooldownMinutes = 30, AutoCreateIncident = true, IsActive = true
            },
            new AlarmRule
            {
                Code = "R20-INTERMITTENT", Name = "Comunicacion intermitente", TriggerEventType = EventType.INTERMITTENT_COMMUNICATION,
                ConditionDescription = "Perdida de conexion repetida en ventana corta",
                ResultingSeverity = Severity.WARNING, DefaultPriority = AlarmPriority.LOW, SlaTargetMinutes = 480,
                CooldownMinutes = 30, AutoCreateIncident = false, IsActive = true
            }
        };

        return rules;
    }
}
