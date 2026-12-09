using TestingPlatform.API.Responses.Auth;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace TestingPlatform.API.Services;

public interface ITokenService
{
    string CreateAccessToken(AuthResponse authResponse);
    string CreateRefreshToken();
    Task SetRefreshTokenAsync(HttpContext httpContext, int userId);
    Task RemoveRefreshTokenAsync(HttpContext httpContext);
    string? GetRefreshToken(HttpContext httpContext);
}
