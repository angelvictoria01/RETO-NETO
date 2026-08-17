namespace VsafeMonitor.Application.RemoteActions;

public interface IRemoteActionService
{
    Task<Guid> ExecuteAsync(ExecuteRemoteActionRequest request, CancellationToken ct = default);

    Task HandleCommandResultAsync(
        string deviceSerial,
        Guid commandId,
        string status,
        string? resultMessage,
        DateTimeOffset completedAt,
        CancellationToken ct = default);
}
