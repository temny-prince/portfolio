using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastruct.Data;
using TestingPlatform.Infrastruct.Exceptions;

namespace TestingPlatform.Infrastruct.Repositories;

public class TestRepository(AppDbContext appDbContext, IMapper mapper, ILogger<TestRepository> logger) : ITestRepository
{
    public async Task<IEnumerable<TestDTO>> GetAllAsync(bool? isPublic, List<int> groupsIds, List<int> studentIds)
    {
        logger.LogInformation("Получение списка тестов с параметрами: isPublic={IsPublic}, groupIdsCount={GroupIdsCount}, studentIdsCount={StudentIdsCount}.", isPublic, groupsIds.Count, studentIds.Count);

        var tests = await appDbContext.Tests
            .AsNoTracking()
            .Include(t => t.Students)
                .ThenInclude(s => s.User)
            .Include(t => t.Groups)
                .ThenInclude(g => g.Direction)
            .Include(t => t.Groups)
                .ThenInclude(g => g.Course)
            .Include(t => t.Groups)
                .ThenInclude(g => g.Project)
            .Include(t => t.Courses)
            .Include(t => t.Projects)
            .Include(t => t.Directions)
            .ToListAsync();

        var filteredTests = tests.AsQueryable();

        if (isPublic is not null)
            filteredTests = filteredTests.Where(t => t.IsPublic == isPublic);

        if (groupsIds.Any())
            filteredTests = filteredTests.Where(t => t.Groups.Any(g => groupsIds.Contains(g.Id)));

        if (studentIds.Any())
            filteredTests = filteredTests.Where(t => t.Students.Any(s => studentIds.Contains(s.Id)));

        var orderedTests = filteredTests
            .OrderByDescending(t => t.PublishedAt.UtcDateTime)
            .ThenBy(t => t.Title)
            .ToList();

        logger.LogInformation("Получено {Count} тестов после фильтрации.", orderedTests.Count);

        return mapper.Map<IEnumerable<TestDTO>>(orderedTests);
    }

    public async Task<TestDTO> GetByIdAsync(int id)
    {
        logger.LogInformation("Попытка получить тест по id {TestId}.", id);

        var test = await appDbContext.Tests
            .AsNoTracking()
            .Include(t => t.Students)
                .ThenInclude(s => s.User)
            .Include(t => t.Groups)
                .ThenInclude(g => g.Direction)
            .Include(t => t.Groups)
                .ThenInclude(g => g.Course)
            .Include(t => t.Groups)
                .ThenInclude(g => g.Project)
            .Include(t => t.Courses)
            .Include(t => t.Projects)
            .Include(t => t.Directions)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (test is null)
        {
            logger.LogWarning("Тест с id {TestId} не найден.", id);
            throw new EntityNotFoundException("Тест не найден.");
        }

        logger.LogInformation("Тест с id {TestId} успешно найден.", id);

        return mapper.Map<TestDTO>(test);
    }

    public async Task<TestDTO> GetForStudentByIdAsync(int id, int studentId)
    {
        logger.LogInformation("Получение теста id={TestId} для студента id={StudentId}.", id, studentId);

        var student = await appDbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == studentId);

        if (student is null)
            throw new EntityNotFoundException("Студент не найден.");

        var test = await appDbContext.Tests
            .AsNoTracking()
            .Include(t => t.Students)
                .ThenInclude(s => s.User)
            .Include(t => t.Groups)
                .ThenInclude(g => g.Direction)
            .Include(t => t.Groups)
                .ThenInclude(g => g.Course)
            .Include(t => t.Groups)
                .ThenInclude(g => g.Project)
            .Include(t => t.Courses)
            .Include(t => t.Projects)
            .Include(t => t.Directions)
            .FirstOrDefaultAsync(t => t.Id == id && t.IsPublic);

        if (test is null)
            throw new EntityNotFoundException("Тест не найден или не доступен студенту.");

        var isAllowed = test.Students.Any(s => s.Id == studentId)
            || test.Groups.Any(g => g.Students.Any(s => s.Id == studentId));

        if (!isAllowed)
            throw new InvalidOperationException("Тест не доступен данному студенту.");

        return mapper.Map<TestDTO>(test);
    }

    public async Task<int> CreateAsync(TestDTO testDto)
    {
        logger.LogInformation("Создание теста с названием \"{Title}\".", testDto.Title);

        var entity = mapper.Map<Test>(testDto);

        var result = await appDbContext.Tests.AddAsync(entity);
        await appDbContext.SaveChangesAsync();

        logger.LogInformation("Тест создан успешно. Id={TestId}.", result.Entity.Id);

        return result.Entity.Id;
    }

    public async Task UpdateAsync(TestDTO testDto)
    {
        logger.LogInformation("Обновление теста с id {TestId}.", testDto.Id);

        var entity = await appDbContext.Tests.FirstOrDefaultAsync(t => t.Id == testDto.Id);

        if (entity is null)
        {
            logger.LogWarning("Попытка обновления несуществующего теста с id {TestId}.", testDto.Id);
            throw new EntityNotFoundException("Тест не найден.");
        }

        entity.Title = testDto.Title;
        entity.Description = testDto.Description;
        entity.IsRepeatable = testDto.IsRepeatable;
        entity.Type = testDto.Type;
        entity.PublishedAt = testDto.PublishedAt;
        entity.Deadline = testDto.Deadline;
        entity.DurationMinutes = testDto.DurationMinutes;
        entity.IsPublic = testDto.IsPublic;
        entity.PassingScore = testDto.PassingScore;
        entity.MaxAttempts = testDto.MaxAttempts;

        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Тест с id {TestId} успешно обновлён.", testDto.Id);
    }

    public async Task DeleteAsync(int id)
    {
        logger.LogInformation("Удаление теста с id {TestId}.", id);

        var entity = await appDbContext.Tests.FirstOrDefaultAsync(t => t.Id == id);

        if (entity is null)
        {
            logger.LogWarning("Попытка удаления несуществующего теста с id {TestId}.", id);
            throw new EntityNotFoundException("Тест не найден.");
        }

        appDbContext.Tests.Remove(entity);
        await appDbContext.SaveChangesAsync();

        logger.LogInformation("Тест с id {TestId} успешно удалён.", id);
    }
}
