namespace VsafeMonitor.Application.Common;

public record DashboardSummaryDto(
    int TotalDevices,
    int OnlineDevices,
    int OfflineDevices,
    int DevicesWithWarning,
    int DevicesDegraded,
    int DevicesOutOfService,
    int DevicesInMaintenance,
    int ActiveAlarmsCritical,
    int ActiveAlarmsDegraded,
    int ActiveAlarmsWarning,
    int OpenIncidents,
    int OpenTickets,
    double AverageHealthScore,
    double SlaComplianceRatePercent,
    List<DeviceStatusBreakdownDto> StatusBreakdown,
    List<ClientHealthDto> ClientHealth);

public record DeviceStatusBreakdownDto(string Status, int Count);

public record ClientHealthDto(Guid ClientId, string ClientName, int DeviceCount, double AverageHealthScore, int ActiveAlarms);
