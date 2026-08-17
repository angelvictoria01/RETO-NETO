using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Application.Simulator;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Api.Controllers;

/// <summary>Panel de control del simulador: activar/normalizar escenarios de falla manualmente en un equipo.</summary>
[ApiController]
[Authorize]
[Route("api/simulator")]
public class SimulatorController : ControllerBase
{
    private readonly VsafeDbContext _db;
    private readonly ISimulatorControlService _simulatorControl;

    private static readonly List<ScenarioCatalogItem> Catalog = new()
    {
        new("DEVICE_OFFLINE", "Equipo fuera de linea", "Conectividad", "CRITICAL"),
        new("HIGH_CPU", "CPU elevada", "Recursos", "WARNING"),
        new("DISK_ALMOST_FULL", "Disco lleno", "Recursos", "WARNING"),
        new("APPLICATION_STOPPED", "Aplicacion detenida", "Software", "CRITICAL"),
        new("PRINTER_OUT_OF_PAPER", "Impresora sin papel", "Impresora", "WARNING"),
        new("PRINTER_JAM", "Impresora atascada", "Impresora", "DEGRADED"),
        new("RECYCLER_DISCONNECTED", "Reciclador desconectado", "Efectivo", "CRITICAL"),
        new("BILL_JAM", "Atasco de billete", "Efectivo", "CRITICAL"),
        new("CASSETTE_ALMOST_FULL", "Casete casi lleno", "Efectivo", "WARNING"),
        new("CASSETTE_FULL", "Casete lleno", "Efectivo", "DEGRADED"),
        new("DENOMINATION_DEPLETED", "Denominacion agotada", "Efectivo", "DEGRADED"),
        new("DOOR_OPEN", "Puerta abierta", "Seguridad", "WARNING"),
        new("VAULT_OPEN_AFTER_HOURS", "Boveda abierta", "Seguridad", "CRITICAL"),
        new("ABNORMAL_VIBRATION", "Vibracion", "Seguridad", "DEGRADED"),
        new("EXTREME_TEMPERATURE", "Temperatura extrema", "Seguridad", "DEGRADED"),
        new("POWER_LOSS", "Perdida de energia", "Seguridad", "WARNING"),
    };

    public SimulatorController(VsafeDbContext db, ISimulatorControlService simulatorControl)
    {
        _db = db;
        _simulatorControl = simulatorControl;
    }

    /// <summary>Catalogo de escenarios disponibles para el panel de control (equipo/escenario/severidad/duracion).</summary>
    [HttpGet("scenarios")]
    [ProducesResponseType(typeof(List<ScenarioCatalogItem>), StatusCodes.Status200OK)]
    public ActionResult<List<ScenarioCatalogItem>> GetScenarios() => Ok(Catalog);

    /// <summary>Activa manualmente un escenario de falla en el equipo seleccionado.</summary>
    [HttpPost("scenarios/activate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Activate([FromBody] ActivateScenarioRequest request)
    {
        var serial = await _db.Devices.Where(d => d.Id == request.DeviceId).Select(d => d.SerialNumber).FirstOrDefaultAsync();
        if (serial is null) return NotFound(new { message = "Equipo no encontrado" });

        var severity = request.Severity ?? Catalog.FirstOrDefault(c => c.EventType == request.EventType)?.DefaultSeverity ?? "WARNING";
        await _simulatorControl.ActivateScenarioAsync(serial, request.EventType, severity, Math.Clamp(request.DurationSeconds, 10, 3600));
        return NoContent();
    }

    /// <summary>Normaliza manualmente la falla activa (fuerza la recuperacion sin esperar el temporizador).</summary>
    [HttpPost("scenarios/normalize")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Normalize([FromBody] NormalizeScenarioRequest request)
    {
        var serial = await _db.Devices.Where(d => d.Id == request.DeviceId).Select(d => d.SerialNumber).FirstOrDefaultAsync();
        if (serial is null) return NotFound(new { message = "Equipo no encontrado" });

        await _simulatorControl.NormalizeScenarioAsync(serial, request.EventType);
        return NoContent();
    }

    /// <summary>
    /// Escenario compuesto (regla 13): dispara vibracion, temperatura extrema y perdida de energia
    /// en secuencia sobre el mismo equipo para activar la alarma de posible ataque fisico combinado.
    /// </summary>
    [HttpPost("scenarios/attack-combo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AttackCombo([FromBody] AttackComboRequest request)
    {
        var serial = await _db.Devices.Where(d => d.Id == request.DeviceId).Select(d => d.SerialNumber).FirstOrDefaultAsync();
        if (serial is null) return NotFound(new { message = "Equipo no encontrado" });

        _ = Task.Run(async () =>
        {
            await _simulatorControl.ActivateScenarioAsync(serial, "ABNORMAL_VIBRATION", "DEGRADED", 300);
            await Task.Delay(TimeSpan.FromSeconds(3));
            await _simulatorControl.ActivateScenarioAsync(serial, "EXTREME_TEMPERATURE", "DEGRADED", 300);
            await Task.Delay(TimeSpan.FromSeconds(3));
            await _simulatorControl.ActivateScenarioAsync(serial, "POWER_LOSS", "CRITICAL", 300);
        });

        return NoContent();
    }
}
