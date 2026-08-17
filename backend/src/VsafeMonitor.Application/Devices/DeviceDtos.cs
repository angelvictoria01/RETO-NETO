namespace VsafeMonitor.Application.Devices;

public record DeviceListItemDto(
    Guid Id,
    string SerialNumber,
    string Name,
    string ClientName,
    string BranchName,
    string ModelName,
    string Category,
    string Status,
    bool IsOnline,
    int HealthScore,
    DateTimeOffset? LastHeartbeatAt,
    double? LastCpuPercent,
    double? LastMemoryPercent,
    double? LastDiskPercent,
    int ActiveAlarmCount);

public record ComponentDto(
    Guid Id,
    string Type,
    string Name,
    string Status,
    string? LastValue,
    DateTimeOffset? LastUpdatedAt);

public record TelemetryPointDto(
    DateTimeOffset Timestamp,
    double CpuPercent,
    double MemoryPercent,
    double DiskPercent);

public record DeviceDetailDto(
    Guid Id,
    string SerialNumber,
    string Name,
    Guid ClientId,
    string ClientName,
    Guid BranchId,
    string BranchName,
    string City,
    string State,
    Guid DeviceModelId,
    string ModelName,
    string Category,
    string Status,
    bool IsOnline,
    int HealthScore,
    string FirmwareVersion,
    string SimulatedIpAddress,
    DateTimeOffset InstalledAt,
    DateTimeOffset? LastHeartbeatAt,
    DateTimeOffset? LastTelemetryAt,
    double? LastCpuPercent,
    double? LastMemoryPercent,
    double? LastDiskPercent,
    List<ComponentDto> Components,
    List<TelemetryPointDto> RecentTelemetry);
