namespace VsafeMonitor.Infrastructure.Common;

public static class FolioGenerator
{
    public static string Generate(string prefix, DateTimeOffset at) =>
        $"{prefix}-{at:yyyyMM}-{Random.Shared.Next(1000, 9999)}";
}
