using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastruct.Data;
using TestingPlatform.Infrastruct.Exceptions;

namespace TestingPlatform.Infrastruct.Repositories;

public class RefreshTokenRepository(AppDbContext appDbContext, IMapper mapper) : IRefreshTokenRepository
{
    public async Task SaveRefreshTokenAsync(int userId, string tokenRaw, DateTime expiresAt)
    {
        var hash = HashRefreshToken(tokenRaw);

        var entity = new RefreshToken
        {
            UserId = userId,
            TokenHash = hash,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt,
            IsActive = true
        };

        appDbContext.RefreshTokens.Add(entity);
        await appDbContext.SaveChangesAsync();
    }

    public async Task<RefreshTokenDTO> RevokeTokenAsync(string tokenRaw)
    {
        var hash = HashRefreshToken(tokenRaw);

        var refreshToken = await appDbContext.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.TokenHash == hash);

        if (refreshToken is null)
            throw new EntityNotFoundException("Токен не найден.");

        refreshToken.RevokedAt = DateTime.UtcNow;
        refreshToken.IsActive = false;

        await appDbContext.SaveChangesAsync();

        return new RefreshTokenDTO
        {
            User = mapper.Map<UserDTO>(refreshToken.User),
            Expires = refreshToken.ExpiresAt
        };
    }

    private static string HashRefreshToken(string token)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(token);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}
