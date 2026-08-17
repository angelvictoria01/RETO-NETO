namespace VsafeMonitor.Application.Common;

public record ClientDto(Guid Id, string Name, string? TaxId, string? ContactName, string? ContactEmail, bool IsActive, int BranchCount, int DeviceCount);

public record BranchDto(Guid Id, Guid ClientId, string ClientName, string Name, string City, string State, int DeviceCount);

public record DeviceModelDto(Guid Id, string Name, string Category, string? Description, int DeviceCount);

public record UserDto(Guid Id, string Email, string FullName, string Role, bool IsActive, Guid? ClientId);
