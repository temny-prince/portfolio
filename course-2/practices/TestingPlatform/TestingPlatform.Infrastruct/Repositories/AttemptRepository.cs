using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastruct.Data;
using TestingPlatform.Infrastruct.Exceptions;

namespace TestingPlatform.Infrastruct.Repositories;

public class AttemptRepository(AppDbContext appDbContext, IMapper mapper, ITestRepository testRepository) : IAttemptRepository
{
    public async Task<int> CreateAsync(AttemptDTO attemptDto)
    {
        var test = await testRepository.GetByIdAsync(attemptDto.TestId);

        if (test is null)
            throw new EntityNotFoundException("Тест не найден.");

        var student = await appDbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == attemptDto.StudentId);

        if (student is null)
            throw new EntityNotFoundException("Студент не найден.");

        if (!test.IsPublic)
            throw new InvalidOperationException("Тест не доступен.");

        var availableTests = await appDbContext.Tests
            .AsNoTracking()
            .Where(t => t.IsPublic)
            .ToListAsync();

        if (availableTests.All(t => t.Id != attemptDto.TestId))
            throw new InvalidOperationException("Доступ запрещен.");

        var lastAttempts = await appDbContext.Attempts
            .Where(a => a.StudentId == attemptDto.StudentId && a.TestId == attemptDto.TestId)
            .ToListAsync();

        var inProgress = lastAttempts.FirstOrDefault(a => a.SubmittedAt == null);
        if (inProgress is not null)
        {
            if (test.DurationMinutes.HasValue)
            {
                var expiresAt = inProgress.StartedAt.AddMinutes(test.DurationMinutes.Value);
                if (DateTimeOffset.UtcNow < expiresAt)
                    throw new InvalidOperationException("Есть незавершённая попытка, время выполнения ещё не истекло.");
            }
            else
            {
                throw new InvalidOperationException("Есть незавершённая попытка. Тест не имеет ограничений по времени, поэтому новую попытку начать нельзя.");
            }
        }

        if (!test.IsRepeatable && lastAttempts.Count > 0)
            throw new InvalidOperationException("Тест нельзя пройти более одного раза.");

        if (test.IsRepeatable && test.MaxAttempts.HasValue && lastAttempts.Count >= test.MaxAttempts.Value)
            throw new InvalidOperationException("Исчерпано количество прохождений теста.");

        var attempt = mapper.Map<Attempt>(attemptDto);
        attempt.StartedAt = DateTimeOffset.UtcNow;
        attempt.Score = 0;

        var created = await appDbContext.Attempts.AddAsync(attempt);
        await appDbContext.SaveChangesAsync();

        return created.Entity.Id;
    }

    public async Task UpdateAsync(AttemptDTO attemptDto)
    {
        var attempt = await appDbContext.Attempts
            .Include(a => a.UserAttemptAnswers)
            .FirstOrDefaultAsync(a => a.Id == attemptDto.Id);

        if (attempt is null)
            throw new EntityNotFoundException("Попытка не найдена.");

        if (attempt.StudentId != attemptDto.StudentId)
            throw new InvalidOperationException("Попытка не принадлежит указанному студенту.");

        if (attempt.SubmittedAt is not null)
            throw new InvalidOperationException("Нельзя завершить уже сданную попытку.");

        attempt.SubmittedAt = DateTimeOffset.UtcNow;
        attempt.Score = attempt.UserAttemptAnswers.Sum(ua => ua.ScoreAwarded);

        var test = await appDbContext.Tests
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == attempt.TestId);

        var testResult = await appDbContext.TestResults
            .FirstOrDefaultAsync(tr => tr.TestId == attempt.TestId && tr.StudentId == attempt.StudentId && tr.AttemptId == attempt.Id);

        if (testResult is null)
        {
            var passed = test is null || test.PassingScore is null || test.PassingScore <= attempt.Score;
            var newResult = new TestResult
            {
                TestId = attempt.TestId,
                StudentId = attempt.StudentId,
                AttemptId = attempt.Id,
                Passed = passed
            };

            await appDbContext.TestResults.AddAsync(newResult);
        }
        else
        {
            var passed = test is null || test.PassingScore is null || test.PassingScore <= attempt.Score;
            testResult.Passed = passed;
        }

        await appDbContext.SaveChangesAsync();
    }
}
