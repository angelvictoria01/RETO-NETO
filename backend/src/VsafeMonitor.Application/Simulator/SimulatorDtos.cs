namespace VsafeMonitor.Application.Simulator;

public record ScenarioCatalogItem(string EventType, string Label, string Category, string DefaultSeverity);

public record ActivateScenarioRequest(Guid DeviceId, string EventType, string? Severity, int DurationSeconds);

public record NormalizeScenarioRequest(Guid DeviceId, string EventType);

public record AttackComboRequest(Guid DeviceId);
