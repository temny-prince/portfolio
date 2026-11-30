using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastruct.Data;
using TestingPlatform.Infrastruct.Exceptions;

namespace TestingPlatform.Infrastruct.Repositories;

public class UserRepository(AppDbContext appDbContext, IMapper mapper, ILogger<UserRepository> logger) : IUserRepository
{
    public async Task<IEnumerable<UserDTO>> GetAllAsync()
    {
        logger.LogInformation("Получение списка пользователей.");

        var users = await appDbContext.Users
            .AsNoTracking()
            .ToListAsync();

        logger.LogInformation("Получено {Count} пользователей.", users.Count);

        return mapper.Map<IEnumerable<UserDTO>>(users);
    }

    public async Task<UserDTO> GetByIdAsync(int id)
    {
        logger.LogInformation("Попытка получить пользователя по id {UserId}.", id);

        var user = await appDbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user is null)
        {
            logger.LogWarning("Пользователь с id {UserId} не найден.", id);
            throw new EntityNotFoundException("Пользователь не найден.");
        }

        logger.LogInformation("Пользователь с id {UserId} успешно найден.", id);

        return mapper.Map<UserDTO>(user);
    }

    public async Task<int> CreateAsync(UserDTO userDto, string password)
    {
        logger.LogInformation("Создание пользователя с логином \"{Login}\".", userDto.Login);

        if (string.IsNullOrWhiteSpace(userDto.Login))
            throw new ArgumentException("Логин обязателен.");

        if (string.IsNullOrWhiteSpace(userDto.Email))
            throw new ArgumentException("Email обязателен.");

        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Пароль обязателен.");

        var exists = await appDbContext.Users
            .AnyAsync(u => u.Login == userDto.Login || u.Email == userDto.Email);

        if (exists)
            throw new ArgumentException("Пользователь с таким логином или email уже существует.");

        var user = mapper.Map<User>(userDto);

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        user.CreatedAt = DateTimeOffset.UtcNow;

        await appDbContext.Users.AddAsync(user);
        await appDbContext.SaveChangesAsync();

        logger.LogInformation("Пользователь создан успешно. Id={UserId}.", user.Id);

        return user.Id;
    }

    public async Task UpdateAsync(UserDTO userDto)
    {
        logger.LogInformation("Обновление пользователя с id {UserId}.", userDto.Id);

        var user = await appDbContext.Users
            .FirstOrDefaultAsync(u => u.Id == userDto.Id);

        if (user is null)
        {
            logger.LogWarning("Попытка обновления несуществующего пользователя с id {UserId}.", userDto.Id);
            throw new EntityNotFoundException("Пользователь не найден.");
        }

        var loginExists = await appDbContext.Users
            .AnyAsync(u => u.Id != userDto.Id && u.Login == userDto.Login);

        if (loginExists)
            throw new ArgumentException($"Пользователь с логином {userDto.Login} уже существует.");

        user.Login = userDto.Login;
        user.Email = userDto.Email;
        user.FirstName = userDto.FirstName;
        user.LastName = userDto.LastName;
        user.MiddleName = userDto.MiddleName;
        user.Role = userDto.Role;

        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Пользователь с id {UserId} успешно обновлён.", userDto.Id);
    }

    public async Task UpdateAsync(UserDTO userDto, string password)
    {
        logger.LogInformation("Обновление пользователя с id {UserId} и сменой пароля.", userDto.Id);

        var user = await appDbContext.Users
            .FirstOrDefaultAsync(u => u.Id == userDto.Id);

        if (user is null)
        {
            logger.LogWarning("Попытка обновления несуществующего пользователя с id {UserId}.", userDto.Id);
            throw new EntityNotFoundException("Пользователь не найден.");
        }

        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Пароль обязателен.");

        var loginExists = await appDbContext.Users
            .AnyAsync(u => u.Id != userDto.Id && u.Login == userDto.Login);

        if (loginExists)
            throw new ArgumentException($"Пользователь с логином {userDto.Login} уже существует.");

        user.Login = userDto.Login;
        user.Email = userDto.Email;
        user.FirstName = userDto.FirstName;
        user.LastName = userDto.LastName;
        user.MiddleName = userDto.MiddleName;
        user.Role = userDto.Role;
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);

        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Пользователь с id {UserId} успешно обновлён вместе с паролем.", userDto.Id);
    }

    public async Task DeleteAsync(int id)
    {
        logger.LogInformation("Удаление пользователя с id {UserId}.", id);

        var user = await appDbContext.Users
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user is null)
        {
            logger.LogWarning("Попытка удаления несуществующего пользователя с id {UserId}.", id);
            throw new EntityNotFoundException("Пользователь не найден.");
        }

        appDbContext.Users.Remove(user);
        await appDbContext.SaveChangesAsync();

        logger.LogInformation("Пользователь с id {UserId} успешно удалён.", id);
    }
}