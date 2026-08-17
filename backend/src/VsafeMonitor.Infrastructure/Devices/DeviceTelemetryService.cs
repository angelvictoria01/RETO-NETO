using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VsafeMonitor.Application.Common;
using VsafeMonitor.Application.Devices;
using VsafeMonitor.Application.RealTime;
using VsafeMonitor.Application.Rules;
using VsafeMonitor.Domain.Entities;
using VsafeMonitor.Domain.Enums;
using VsafeMonitor.Infrastructure.Mqtt;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Infrastructure.Devices;

public class DeviceTelemetryService : IDeviceTelemetryService
{
    private readonly VsafeDbContext _db;
    private readonly IRealtimeNotifier _notifier;
    private readonly IAlarmEngine _alarmEngine;
    private readonly MqttOptions _options;
    private readonly ILogger<DeviceTelemetryService> _logger;

    private static readonly HashSet<AlarmStatus> TerminalStatuses = new()
    {
        AlarmStatus.RESOLVED, AlarmStatus.CLOSED, AlarmStatus.FALSE_POSITIVE, AlarmStatus.DUPLICATE
    };

    public DeviceTelemetryService(
        VsafeDbContext db,
        IRealtimeNotifier notifier,
        IAlarmEngine alarmEngine,
        IOptions<MqttOptions> options,
        ILogger<DeviceTelemetryService> logger)
    {
        _db = db;
        _notifier = notifier;
        _alarmEngine = alarmEngine;
        _options = options.Value;
        _logger = logger;
    }

    public async Task ProcessHeartbeatAsync(string deviceSerial, DateTimeOffset timestamp, string? firmwareVersion, CancellationToken ct = default)
    {
        var device = await _db.Devices.FirstOrDefaultAsync(d => d.SerialNumber == deviceSerial, ct);
        if (device is null)
        {
            _logger.LogWarning("Heartbeat de equipo desconocido: {Serial}", deviceSerial);
            return;
        }

        var wasOffline = !device.IsOnline || device.Status == DeviceStatus.OFFLINE;

        device.LastHeartbeatAt = timestamp;
        device.IsOnline = true;
        if (!string.IsNullOrWhiteSpace(firmwareVersion)) device.FirmwareVersion = firmwareVersion;
        if (device.Status == DeviceStatus.UNKNOWN) device.Status = DeviceStatus.ONLINE;
        device.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(ct);

        if (wasOffline)
        {
            await _alarmEngine.ProcessDeviceEventAsync(
                device.Id, EventType.RECOVERY, Severity.NORMAL,
                "Comunicacion restablecida", null, timestamp,
                relatedEventType: EventType.DEVICE_OFFLINE, ct: ct);
        }

        await _notifier.NotifyDeviceUpdatedAsync(device.Id, ct);
    }

    public async Task ProcessTelemetryAsync(
        string deviceSerial,
        DateTimeOffset timestamp,
        double cpuPercent,
        double memoryPercent,
        double diskPercent,
        List<ComponentReadingInput>? components,
        CancellationToken ct = default)
    {
        var device = await _db.Devices
            .Include(d => d.Components)
            .FirstOrDefaultAsync(d => d.SerialNumber == deviceSerial, ct);
        if (device is null)
        {
            _logger.LogWarning("Telemetria de equipo desconocido: {Serial}", deviceSerial);
            return;
        }

        var wasOffline = !device.IsOnline || device.Status == DeviceStatus.OFFLINE;

        device.LastTelemetryAt = timestamp;
        device.LastHeartbeatAt = timestamp;
        device.IsOnline = true;
        device.LastCpuPercent = cpuPercent;
        device.LastMemoryPercent = memoryPercent;
        device.LastDiskPercent = diskPercent;
        if (device.Status == DeviceStatus.UNKNOWN) device.Status = DeviceStatus.ONLINE;

        _db.TelemetrySnapshots.Add(new TelemetrySnapshot
        {
            DeviceId = device.Id,
            Timestamp = timestamp,
            CpuPercent = cpuPercent,
            MemoryPercent = memoryPercent,
            DiskPercent = diskPercent,
            ExtraJson = components is null ? null : JsonSerializer.Serialize(components)
        });

        if (components is not null)
        {
            foreach (var reading in components)
            {
                if (!Enum.TryParse<ComponentType>(reading.Type, ignoreCase: true, out var type)) continue;
                if (!Enum.TryParse<ComponentStatus>(reading.Status, ignoreCase: true, out var status)) status = ComponentStatus.UNKNOWN;

                var component = device.Components.FirstOrDefault(c => c.Type == type && c.Name == reading.Name);
                if (component is null)
                {
                    component = new Component { DeviceId = device.Id, Type = type, Name = reading.Name };
                    device.Components.Add(component);
                }
                component.Status = status;
                component.LastValue = reading.Value;
                component.LastUpdatedAt = timestamp;
            }
        }

        var activeAlarms = await _db.Alarms
            .Where(a => a.DeviceId == device.Id && !TerminalStatuses.Contains(a.Status) && a.Status != AlarmStatus.SUPPRESSED && a.Status != AlarmStatus.MAINTENANCE)
            .Select(a => a.Severity)
            .ToListAsync(ct);

        device.HealthScore = HealthScoreCalculator.Calculate(
            device.IsOnline,
            activeAlarms.Count(s => s == Severity.CRITICAL),
            activeAlarms.Count(s => s == Severity.DEGRADED),
            activeAlarms.Count(s => s == Severity.WARNING),
            cpuPercent, memoryPercent, diskPercent);
        device.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(ct);

        if (wasOffline)
        {
            await _alarmEngine.ProcessDeviceEventAsync(
                device.Id, EventType.RECOVERY, Severity.NORMAL,
                "Comunicacion restablecida", null, timestamp,
                relatedEventType: EventType.DEVICE_OFFLINE, ct: ct);
        }

        await _notifier.NotifyDeviceUpdatedAsync(device.Id, ct);

        // Reglas de umbral sobre telemetria (CPU/memoria/disco), incluyendo duracion sostenida.
        await _alarmEngine.EvaluateTelemetryThresholdsAsync(device.Id, timestamp, cpuPercent, memoryPercent, diskPercent, ct);
    }

    public async Task<int> DetectOfflineDevicesAsync(CancellationToken ct = default)
    {
        var offlineRule = await _db.AlarmRules
            .Where(r => r.IsActive && r.TriggerEventType == EventType.DEVICE_OFFLINE && r.HeartbeatAbsenceMinutes != null)
            .OrderBy(r => r.HeartbeatAbsenceMinutes)
            .FirstOrDefaultAsync(ct);

        var thresholdSeconds = offlineRule?.HeartbeatAbsenceMinutes * 60 ?? _options.OfflineThresholdSeconds;
        var threshold = DateTimeOffset.UtcNow.AddSeconds(-thresholdSeconds);

        var staleDevices = await _db.Devices
            .Where(d => d.IsOnline && d.Status != DeviceStatus.RETIRED &&
                        (d.LastHeartbeatAt == null || d.LastHeartbeatAt < threshold))
            .ToListAsync(ct);

        foreach (var device in staleDevices)
        {
            device.IsOnline = false;
            device.UpdatedAt = DateTimeOffset.UtcNow;
        }

        if (staleDevices.Count > 0) await _db.SaveChangesAsync(ct);

        foreach (var device in staleDevices)
        {
            await _alarmEngine.ProcessDeviceEventAsync(
                device.Id, EventType.DEVICE_OFFLINE, Severity.CRITICAL,
                $"Equipo sin heartbeat por mas de {thresholdSeconds / 60} minutos", null, DateTimeOffset.UtcNow, ct: ct);
        }

        return staleDevices.Count;
    }
}
