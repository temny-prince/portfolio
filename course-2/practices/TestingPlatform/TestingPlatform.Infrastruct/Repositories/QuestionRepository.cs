using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastruct.Data;
using TestingPlatform.Infrastruct.Exceptions;

namespace TestingPlatform.Infrastruct.Repositories;

public class QuestionRepository(AppDbContext appDbContext, IMapper mapper, ILogger<QuestionRepository> logger) : IQuestionRepository
{
    public async Task<IEnumerable<QuestionDTO>> GetAllAsync()
    {
        logger.LogInformation("Получение списка вопросов.");

        var questions = await appDbContext.Questions
            .AsNoTracking()
            .Include(q => q.Answers)
            .ToListAsync();

        logger.LogInformation("Получено {Count} вопросов.", questions.Count);

        return mapper.Map<IEnumerable<QuestionDTO>>(questions);
    }

    public async Task<QuestionDTO> GetByIdAsync(int id)
    {
        logger.LogInformation("Попытка получить вопрос по id {QuestionId}.", id);

        var question = await appDbContext.Questions
            .AsNoTracking()
            .Include(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (question is null)
        {
            logger.LogWarning("Вопрос с id {QuestionId} не найден.", id);
            throw new EntityNotFoundException("Вопрос не найден.");
        }

        logger.LogInformation("Вопрос с id {QuestionId} успешно найден.", id);

        return mapper.Map<QuestionDTO>(question);
    }

    public async Task<int> CreateAsync(QuestionDTO questionDto)
    {
        logger.LogInformation("Создание вопроса для теста с id {TestId}.", questionDto.TestId);

        var question = mapper.Map<Question>(questionDto);

        var result = await appDbContext.Questions.AddAsync(question);
        await appDbContext.SaveChangesAsync();

        logger.LogInformation("Вопрос создан успешно. Id={QuestionId}.", result.Entity.Id);

        return result.Entity.Id;
    }

    public async Task UpdateAsync(QuestionDTO questionDto)
    {
        logger.LogInformation("Обновление вопроса с id {QuestionId}.", questionDto.Id);

        var question = await appDbContext.Questions
            .FirstOrDefaultAsync(q => q.Id == questionDto.Id);

        if (question is null)
        {
            logger.LogWarning("Попытка обновления несуществующего вопроса с id {QuestionId}.", questionDto.Id);
            throw new EntityNotFoundException("Вопрос не найден.");
        }

        question.Text = questionDto.Text;
        question.Number = questionDto.Number;
        question.Description = questionDto.Description;
        question.AnswerType = questionDto.AnswerType;
        question.IsScoring = questionDto.IsScoring;
        question.MaxScore = questionDto.MaxScore;
        question.TestId = questionDto.TestId;

        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Вопрос с id {QuestionId} успешно обновлён.", questionDto.Id);
    }

    public async Task DeleteAsync(int id)
    {
        logger.LogInformation("Удаление вопроса с id {QuestionId}.", id);

        var question = await appDbContext.Questions
            .FirstOrDefaultAsync(q => q.Id == id);

        if (question is null)
        {
            logger.LogWarning("Попытка удаления несуществующего вопроса с id {QuestionId}.", id);
            throw new EntityNotFoundException("Вопрос не найден.");
        }

        appDbContext.Questions.Remove(question);
        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Вопрос с id {QuestionId} успешно удалён.", id);
    }
}
