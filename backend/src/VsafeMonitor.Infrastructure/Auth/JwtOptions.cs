namespace VsafeMonitor.Infrastructure.Auth;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "vsafe-monitor-cloud";
    public string Audience { get; set; } = "vsafe-monitor-cloud";
    public string SigningKey { get; set; } = default!;
    public int ExpiryMinutes { get; set; } = 480;
}
