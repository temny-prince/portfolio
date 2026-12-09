using TestingPlatform.Application.DTOs;

namespace TestingPlatform.Application.Interfaces;

public interface IRefreshTokenRepository
{
    Task SaveRefreshTokenAsync(int userId, string tokenRaw, DateTime expiresAt);
    Task<RefreshTokenDTO> RevokeTokenAsync(string tokenRaw);
}
