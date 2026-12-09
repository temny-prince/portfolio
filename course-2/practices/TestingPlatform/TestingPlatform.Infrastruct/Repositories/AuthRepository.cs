using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Infrastruct.Data;
using TestingPlatform.Infrastruct.Exceptions;

namespace TestingPlatform.Infrastruct.Repositories;

public class AuthRepository(AppDbContext appDbContext, IMapper mapper) : IAuthRepository
{
    public async Task<UserDTO> AuthorizeUser(UserLoginDto userLoginDto)
    {
        var user = await appDbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Login == userLoginDto.Login);

        if (user is null)
            throw new EntityNotFoundException($"Пользователь {userLoginDto.Login} не найден.");

        if (!BCrypt.Net.BCrypt.Verify(userLoginDto.Password, user.PasswordHash))
            throw new ArgumentException("Введен неверный пароль.");

        return mapper.Map<UserDTO>(user);
    }
}
