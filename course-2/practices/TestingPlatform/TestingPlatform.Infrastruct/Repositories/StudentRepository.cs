using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastruct.Data;
using TestingPlatform.Infrastruct.Exceptions;

namespace TestingPlatform.Infrastruct.Repositories;

public class StudentRepository(AppDbContext appDbContext, IMapper mapper, ILogger<StudentRepository> logger) : IStudentRepository
{
    public async Task<IEnumerable<StudentDTO>> GetAllAsync()
    {
        logger.LogInformation("Получение списка студентов.");

        var students = await appDbContext.Students
            .AsNoTracking()
            .Include(s => s.User)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Direction)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Course)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Project)
            .ToListAsync();

        logger.LogInformation("Получено {Count} студентов.", students.Count);

        return mapper.Map<IEnumerable<StudentDTO>>(students);
    }

    public async Task<StudentDTO> GetByIdAsync(int id)
    {
        logger.LogInformation("Попытка получить студента по id {StudentId}.", id);

        var student = await appDbContext.Students
            .AsNoTracking()
            .Include(s => s.User)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Direction)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Course)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Project)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student is null)
        {
            logger.LogWarning("Студент с id {StudentId} не найден.", id);
            throw new EntityNotFoundException("Студент не найден.");
        }

        logger.LogInformation("Студент с id {StudentId} успешно найден.", id);

        return mapper.Map<StudentDTO>(student);
    }

    public async Task<StudentDTO?> GetStudentByUserId(int userId)
    {
        logger.LogInformation("Поиск студента по UserId {UserId}.", userId);

        var student = await appDbContext.Students
            .AsNoTracking()
            .Include(s => s.User)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Direction)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Course)
            .Include(s => s.Groups)
                .ThenInclude(g => g.Project)
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student is null)
        {
            logger.LogInformation("У пользователя {UserId} нет записи студента.", userId);
            return null;
        }

        return mapper.Map<StudentDTO>(student);
    }

    public async Task<int> CreateAsync(StudentDTO studentDto)
    {
        logger.LogInformation("Создание студента для пользователя с id {UserId}.", studentDto.UserId);

        var student = mapper.Map<Student>(studentDto);

        await appDbContext.Students.AddAsync(student);
        await appDbContext.SaveChangesAsync();

        logger.LogInformation("Студент создан успешно. Id={StudentId}.", student.Id);

        return student.Id;
    }

    public async Task UpdateAsync(StudentDTO studentDto)
    {
        logger.LogInformation("Обновление студента с id {StudentId}.", studentDto.Id);

        var student = await appDbContext.Students
            .FirstOrDefaultAsync(s => s.Id == studentDto.Id);

        if (student is null)
        {
            logger.LogWarning("Попытка обновления несуществующего студента с id {StudentId}.", studentDto.Id);
            throw new EntityNotFoundException("Студент не найден.");
        }

        student.Phone = studentDto.Phone;
        student.VkProfileLink = studentDto.VkProfileLink;

        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Студент с id {StudentId} успешно обновлён.", studentDto.Id);
    }

    public async Task DeleteAsync(int id)
    {
        logger.LogInformation("Удаление студента с id {StudentId}.", id);

        var student = await appDbContext.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student is null)
        {
            logger.LogWarning("Попытка удаления несуществующего студента с id {StudentId}.", id);
            throw new EntityNotFoundException("Студент не найден.");
        }

        appDbContext.Students.Remove(student);

        if (student.User is not null)
            appDbContext.Users.Remove(student.User);

        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Студент с id {StudentId} успешно удалён.", id);
    }
}