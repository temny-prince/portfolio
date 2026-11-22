using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastruct.Data;
using TestingPlatform.Infrastruct.Exceptions;

namespace TestingPlatform.Infrastruct.Repositories;

public class TestRepository(AppDbContext appDbContext, IMapper mapper) : ITestRepository
{
    public async Task<IEnumerable<TestDTO>> GetAllAsync(bool? isPublic, List<int> groupsIds, List<int> studentIds)
    {
        var tests = appDbContext.Tests
            .OrderByDescending(t => t.PublishedAt)
            .ThenBy(t => t.Title)
            .AsNoTracking()
            .AsQueryable();

        if (isPublic is not null)
            tests = tests.Where(t => t.IsPublic == isPublic);

        if (groupsIds.Any())
            tests = tests.Where(t => t.Groups.Any(g => groupsIds.Contains(g.Id)));

        if (studentIds.Any())
            tests = tests.Where(t => t.Students.Any(s => studentIds.Contains(s.Id)));

        var materializedTests = await tests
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

        return mapper.Map<IEnumerable<TestDTO>>(materializedTests);
    }

    public async Task<TestDTO> GetByIdAsync(int id)
    {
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
            throw new EntityNotFoundException("Тест не найден");

        return mapper.Map<TestDTO>(test);
    }

    public async Task<int> CreateAsync(TestDTO testDto)
    {
        var entity = mapper.Map<Test>(testDto);

        var result = await appDbContext.Tests.AddAsync(entity);
        await appDbContext.SaveChangesAsync();

        return result.Entity.Id;
    }

    public async Task UpdateAsync(TestDTO testDto)
    {
        var entity = await appDbContext.Tests.FirstOrDefaultAsync(t => t.Id == testDto.Id);

        if (entity is null)
            throw new EntityNotFoundException("Тест не найден.");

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
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await appDbContext.Tests.FirstOrDefaultAsync(t => t.Id == id);

        if (entity is null)
            throw new EntityNotFoundException("Тест не найден.");

        appDbContext.Tests.Remove(entity);
        await appDbContext.SaveChangesAsync();
    }
}
