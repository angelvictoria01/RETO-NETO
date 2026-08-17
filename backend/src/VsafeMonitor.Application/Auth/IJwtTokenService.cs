using VsafeMonitor.Domain.Entities;

namespace VsafeMonitor.Application.Auth;

public interface IJwtTokenService
{
    string GenerateToken(User user, out DateTimeOffset expiresAt);
}
