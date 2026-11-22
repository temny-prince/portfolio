using TestingPlatform.Application.DTOs;

namespace TestingPlatform.Application.Interfaces;

public interface IQuestionRepository
{
    Task<IEnumerable<QuestionDTO>> GetAllAsync();
    Task<QuestionDTO> GetByIdAsync(int id);
    Task<int> CreateAsync(QuestionDTO questionDto);
    Task UpdateAsync(QuestionDTO questionDto);
    Task DeleteAsync(int id);
}
