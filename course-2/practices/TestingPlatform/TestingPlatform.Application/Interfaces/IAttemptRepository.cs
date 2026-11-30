using TestingPlatform.Application.DTOs;

namespace TestingPlatform.Application.Interfaces;

public interface IAttemptRepository
{
    Task<int> CreateAsync(AttemptDTO attemptDto);
    Task UpdateAsync(AttemptDTO attemptDto);
}
