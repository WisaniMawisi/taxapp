using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Google.Apis.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TaxApp.Application.Interfaces;
using TaxApp.Domain.Entities;
using TaxApp.Infrastructure.Configuration;
using TaxApp.Infrastructure.Data;
using TaxApp.Shared.DTOs;

namespace TaxApp.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly JwtSettings _jwt;
    private readonly GoogleAuthSettings _google;

    public AuthService(AppDbContext db, IOptions<JwtSettings> jwt, IOptions<GoogleAuthSettings> google)
    {
        _db = db;
        _jwt = jwt.Value;
        _google = google.Value;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            throw new ArgumentException("Email and password are required");

        var email = req.Email.Trim().ToLowerInvariant();
        var exists = await _db.Users.AnyAsync(u => u.Email == email, ct);
        if (exists) throw new InvalidOperationException("Email already registered");

        var user = new User
        {
            Email = email,
            FullName = req.FullName?.Trim() ?? string.Empty,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        return BuildResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest req, CancellationToken ct = default)
    {
        var email = req.Email.Trim().ToLowerInvariant();

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct)
            ?? throw new UnauthorizedAccessException("Invalid credentials");

        if (string.IsNullOrEmpty(user.PasswordHash) ||
            !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials");

        return BuildResponse(user);
    }

    public async Task<AuthResponse> LoginWithGoogleAsync(GoogleLoginRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_google.ClientId))
            throw new InvalidOperationException("Google ClientId not configured");

        var payload = await GoogleJsonWebSignature.ValidateAsync(req.IdToken, new GoogleJsonWebSignature.ValidationSettings
        {
            Audience = new[] { _google.ClientId }
        });

        var email = payload.Email.ToLowerInvariant();

        var user = await _db.Users.FirstOrDefaultAsync(
            u => u.GoogleId == payload.Subject || u.Email == email, ct);

        if (user is null)
        {
            user = new User
            {
                Email = email,
                FullName = payload.Name ?? email,
                GoogleId = payload.Subject
            };

            _db.Users.Add(user);
        }
        else if (user.GoogleId is null)
        {
            user.GoogleId = payload.Subject;
        }

        await _db.SaveChangesAsync(ct);

        return BuildResponse(user);
    }

    private AuthResponse BuildResponse(User user)
    {
        var token = GenerateJwt(user);
        return new AuthResponse(token, user.Id, user.Email, user.FullName);
    }

    private string GenerateJwt(User user)
    {
        if (_jwt.Secret.Length < 32)
            throw new InvalidOperationException("Jwt:Secret must be at least 32 characters");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("name", user.FullName)
        };

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(_jwt.ExpiryHours),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}