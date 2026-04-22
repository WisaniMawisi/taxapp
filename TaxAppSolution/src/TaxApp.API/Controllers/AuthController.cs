using Microsoft.AspNetCore.Mvc;
using TaxApp.Application.Interfaces;
using TaxApp.Shared.DTOs;

namespace TaxApp.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest req, CancellationToken ct) =>
        Ok(await _auth.RegisterAsync(req, ct));

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest req, CancellationToken ct)
    {
        try { return Ok(await _auth.LoginAsync(req, ct)); }
        catch (UnauthorizedAccessException) { return Unauthorized(new { message = "Invalid credentials" }); }
    }

    [HttpPost("google")]
    public async Task<ActionResult<AuthResponse>> Google(GoogleLoginRequest req, CancellationToken ct) =>
        Ok(await _auth.LoginWithGoogleAsync(req, ct));
}