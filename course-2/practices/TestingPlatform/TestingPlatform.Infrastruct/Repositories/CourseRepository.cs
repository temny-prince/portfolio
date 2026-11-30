using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastruct.Data;
using TestingPlatform.Infrastruct.Exceptions;

namespace TestingPlatform.Infrastruct.Repositories;

public class CourseRepository(AppDbContext appDbContext, IMapper mapper, ILogger<CourseRepository> logger) : ICourseRepository
{
    public async Task<IEnumerable<CourseDTO>> GetAllAsync()
    {
        logger.LogInformation("Получение списка курсов.");

        var courses = await appDbContext.Courses
            .AsNoTracking()
            .ToListAsync();

        logger.LogInformation("Получено {Count} курсов.", courses.Count);

        return mapper.Map<IEnumerable<CourseDTO>>(courses);
    }

    public async Task<CourseDTO> GetByIdAsync(int id)
    {
        logger.LogInformation("Попытка получить курс по id {CourseId}.", id);

        var course = await appDbContext.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course is null)
        {
            logger.LogWarning("Курс с id {CourseId} не найден.", id);
            throw new EntityNotFoundException("Курс не найден.");
        }

        logger.LogInformation("Курс с id {CourseId} успешно найден.", id);

        return mapper.Map<CourseDTO>(course);
    }

    public async Task<int> CreateAsync(CourseDTO courseDto)
    {
        logger.LogInformation("Создание курса \"{CourseName}\".", courseDto.Name);

        var course = mapper.Map<Course>(courseDto);

        await appDbContext.Courses.AddAsync(course);
        await appDbContext.SaveChangesAsync();

        logger.LogInformation("Курс создан успешно. Id={CourseId}.", course.Id);

        return course.Id;
    }

    public async Task UpdateAsync(CourseDTO courseDto)
    {
        logger.LogInformation("Обновление курса с id {CourseId}.", courseDto.Id);

        var course = await appDbContext.Courses
            .FirstOrDefaultAsync(c => c.Id == courseDto.Id);

        if (course is null)
        {
            logger.LogWarning("Попытка обновления несуществующего курса с id {CourseId}.", courseDto.Id);
            throw new EntityNotFoundException("Курс не найден.");
        }

        course.Name = courseDto.Name;

        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Курс с id {CourseId} успешно обновлён.", courseDto.Id);
    }

    public async Task DeleteAsync(int id)
    {
        logger.LogInformation("Удаление курса с id {CourseId}.", id);

        var course = await appDbContext.Courses
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course is null)
        {
            logger.LogWarning("Попытка удаления несуществующего курса с id {CourseId}.", id);
            throw new EntityNotFoundException("Курс не найден.");
        }

        appDbContext.Courses.Remove(course);
        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Курс с id {CourseId} успешно удалён.", id);
    }
}
