using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VsafeMonitor.Application.Auth;
using VsafeMonitor.Infrastructure.Persistence;

namespace VsafeMonitor.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly VsafeDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthController(VsafeDbContext db, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    /// <summary>Autentica un usuario demo y emite un JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive);
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Credenciales invalidas" });
        }

        var token = _jwtTokenService.GenerateToken(user, out var expiresAt);
        return Ok(new LoginResponse(token, expiresAt, user.Id, user.Email, user.FullName, user.Role.ToString()));
    }
}
