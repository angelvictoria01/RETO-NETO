namespace VsafeMonitor.Simulator.Data;

/// <summary>
/// Replica deterministica del catalogo de categorias asignado por el seed del backend
/// (VsafeMonitor.Infrastructure/Persistence/Seed/DbSeederDevices.cs) para que el serial
/// VSF-000N del simulador corresponda al mismo modelo/categoria que el equipo sembrado en
/// PostgreSQL. [VALIDAR CON DESARROLLO] acoplamiento por convencion, no por API.
/// </summary>
public static class DeviceCatalog
{
    public static readonly string[] Categories = { "SMART_SAFE", "CASH_RECYCLER", "VAULT", "KIOSK", "DEPOSITOR" };
    public static readonly string[] ModelNames = { "VSAFE Cash 200", "VSAFE Cash 400", "VSAFE Vault FJ01", "VSAFE Kiosk 21", "VSAFE PayHub S300" };

    public static string CategoryForSerial(int serialNumber) => Categories[(serialNumber - 1) % Categories.Length];
    public static string ModelNameForSerial(int serialNumber) => ModelNames[(serialNumber - 1) % ModelNames.Length];

    private static readonly Dictionary<string, string[]> FaultsByCategory = new()
    {
        ["SMART_SAFE"] = new[] { "HIGH_CPU", "HIGH_MEMORY", "DISK_ALMOST_FULL", "APPLICATION_STOPPED", "SERVICE_STOPPED", "DOOR_OPEN", "POWER_LOSS", "INTERMITTENT_COMMUNICATION" },
        ["CASH_RECYCLER"] = new[] { "RECYCLER_DISCONNECTED", "BILL_JAM", "CASSETTE_ALMOST_FULL", "CASSETTE_FULL", "DENOMINATION_DEPLETED", "HIGH_CPU", "DOOR_OPEN" },
        ["VAULT"] = new[] { "DOOR_OPEN", "VAULT_OPEN_AFTER_HOURS", "ABNORMAL_VIBRATION", "EXTREME_TEMPERATURE", "POSSIBLE_PHYSICAL_ATTACK", "POWER_LOSS" },
        ["KIOSK"] = new[] { "PRINTER_OUT_OF_PAPER", "PRINTER_JAM", "APPLICATION_STOPPED", "HIGH_CPU", "HIGH_MEMORY", "DISK_ALMOST_FULL", "INTERMITTENT_COMMUNICATION" },
        ["DEPOSITOR"] = new[] { "PRINTER_OUT_OF_PAPER", "PRINTER_JAM", "CASSETTE_ALMOST_FULL", "CASSETTE_FULL", "BILL_JAM", "SERVICE_STOPPED" }
    };

    private static readonly Dictionary<string, string> SeverityByEventType = new()
    {
        ["INTERMITTENT_COMMUNICATION"] = "WARNING",
        ["HIGH_CPU"] = "WARNING",
        ["HIGH_MEMORY"] = "WARNING",
        ["DISK_ALMOST_FULL"] = "WARNING",
        ["APPLICATION_STOPPED"] = "CRITICAL",
        ["SERVICE_STOPPED"] = "DEGRADED",
        ["PRINTER_OUT_OF_PAPER"] = "WARNING",
        ["PRINTER_JAM"] = "DEGRADED",
        ["RECYCLER_DISCONNECTED"] = "CRITICAL",
        ["BILL_JAM"] = "CRITICAL",
        ["CASSETTE_ALMOST_FULL"] = "WARNING",
        ["CASSETTE_FULL"] = "DEGRADED",
        ["DENOMINATION_DEPLETED"] = "DEGRADED",
        ["DOOR_OPEN"] = "WARNING",
        ["VAULT_OPEN_AFTER_HOURS"] = "CRITICAL",
        ["ABNORMAL_VIBRATION"] = "DEGRADED",
        ["EXTREME_TEMPERATURE"] = "DEGRADED",
        ["POWER_LOSS"] = "CRITICAL",
        ["POSSIBLE_PHYSICAL_ATTACK"] = "CRITICAL"
    };

    private static readonly Dictionary<string, string> FriendlyMessages = new()
    {
        ["INTERMITTENT_COMMUNICATION"] = "Comunicacion intermitente detectada",
        ["HIGH_CPU"] = "Uso de CPU sostenido sobre el umbral",
        ["HIGH_MEMORY"] = "Uso de memoria sostenido sobre el umbral",
        ["DISK_ALMOST_FULL"] = "Espacio en disco por debajo del umbral",
        ["APPLICATION_STOPPED"] = "El proceso principal de la aplicacion dejo de responder",
        ["SERVICE_STOPPED"] = "Un servicio del sistema operativo se detuvo",
        ["PRINTER_OUT_OF_PAPER"] = "La impresora se quedo sin papel",
        ["PRINTER_JAM"] = "Atasco detectado en el modulo de impresion",
        ["RECYCLER_DISCONNECTED"] = "El modulo reciclador dejo de responder",
        ["BILL_JAM"] = "Atasco de billetes en el transporte",
        ["CASSETTE_ALMOST_FULL"] = "Casete cerca de su capacidad maxima",
        ["CASSETTE_FULL"] = "Casete lleno, requiere atencion",
        ["DENOMINATION_DEPLETED"] = "Denominacion agotada en el dispensado",
        ["DOOR_OPEN"] = "Puerta principal abierta",
        ["VAULT_OPEN_AFTER_HOURS"] = "Boveda abierta fuera de horario operativo",
        ["ABNORMAL_VIBRATION"] = "Vibracion fuera de rango normal",
        ["EXTREME_TEMPERATURE"] = "Temperatura interna fuera de rango",
        ["POWER_LOSS"] = "Perdida de energia electrica principal",
        ["POSSIBLE_PHYSICAL_ATTACK"] = "Patron de sensores compatible con manipulacion fisica"
    };

    public static string[] GetApplicableFaults(string category) =>
        FaultsByCategory.TryGetValue(category, out var faults) ? faults : Array.Empty<string>();

    public static string GetSeverity(string eventType) =>
        SeverityByEventType.GetValueOrDefault(eventType, "WARNING");

    public static string GetFriendlyMessage(string eventType) =>
        FriendlyMessages.GetValueOrDefault(eventType, eventType);
}
