using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TestingPlatform.API.Constants;
using TestingPlatform.API.Responses.Auth;
using TestingPlatform.API.Settings;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Services;

public class TokenService(IOptions<JwtSettings> options, IRefreshTokenRepository refreshTokenRepository) : ITokenService
{
    private readonly JwtSettings _settings = options.Value;

    public string CreateAccessToken(AuthResponse authResponse)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, authResponse.Id.ToString()),
            new(ClaimTypes.Name, authResponse.Login),
            new(ClaimTypes.Email, authResponse.Email),
            new(ClaimTypes.Role, authResponse.Role.ToString())
        };

        if (authResponse.Student is not null)
            claims.Add(new Claim(TestingPlatformClaimTypes.StudentId, authResponse.Student.Id.ToString()));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string CreateRefreshToken()
    {
        var bytes = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }

    public async Task SetRefreshTokenAsync(HttpContext httpContext, int userId)
    {
        var refreshToken = CreateRefreshToken();
        var expiresAt = DateTime.UtcNow.AddDays(_settings.RefreshTokenDays);

        await refreshTokenRepository.SaveRefreshTokenAsync(userId, refreshToken, expiresAt);

        httpContext.Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = expiresAt
        });
    }

    public async Task RemoveRefreshTokenAsync(HttpContext httpContext)
    {
        if (!httpContext.Request.Cookies.TryGetValue("refreshToken", out var token) || string.IsNullOrWhiteSpace(token))
            return;

        await refreshTokenRepository.RevokeTokenAsync(token);
        httpContext.Response.Cookies.Delete("refreshToken");
    }

    public string? GetRefreshToken(HttpContext httpContext)
    {
        httpContext.Request.Cookies.TryGetValue("refreshToken", out var token);
        return string.IsNullOrWhiteSpace(token) ? null : token;
    }
}
