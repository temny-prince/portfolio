using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastruct.Data;
using TestingPlatform.Infrastruct.Exceptions;

namespace TestingPlatform.Infrastruct.Repositories;

public class AnswerRepository(AppDbContext appDbContext, IMapper mapper, ILogger<AnswerRepository> logger) : IAnswerRepository
{
    public async Task<IEnumerable<AnswerDTO>> GetAllAsync()
    {
        logger.LogInformation("Получение списка ответов.");

        var answers = await appDbContext.Answers
            .AsNoTracking()
            .ToListAsync();

        logger.LogInformation("Получено {Count} ответов.", answers.Count);

        return mapper.Map<IEnumerable<AnswerDTO>>(answers);
    }

    public async Task<AnswerDTO> GetByIdAsync(int id)
    {
        logger.LogInformation("Попытка получить ответ по id {AnswerId}.", id);

        var answer = await appDbContext.Answers
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (answer is null)
        {
            logger.LogWarning("Ответ с id {AnswerId} не найден.", id);
            throw new EntityNotFoundException("Ответ не найден.");
        }

        logger.LogInformation("Ответ с id {AnswerId} успешно найден.", id);

        return mapper.Map<AnswerDTO>(answer);
    }

    public async Task<int> CreateAsync(AnswerDTO answerDto)
    {
        logger.LogInformation("Создание ответа для вопроса с id {QuestionId}.", answerDto.QuestionId);

        var entity = mapper.Map<Answer>(answerDto);

        await appDbContext.Answers.AddAsync(entity);
        await appDbContext.SaveChangesAsync();

        logger.LogInformation("Ответ создан успешно. Id={AnswerId}.", entity.Id);

        return entity.Id;
    }

    public async Task UpdateAsync(AnswerDTO answerDto)
    {
        logger.LogInformation("Обновление ответа с id {AnswerId}.", answerDto.Id);

        var entity = await appDbContext.Answers.FirstOrDefaultAsync(a => a.Id == answerDto.Id);

        if (entity is null)
        {
            logger.LogWarning("Попытка обновления несуществующего ответа с id {AnswerId}.", answerDto.Id);
            throw new EntityNotFoundException("Ответ не найден.");
        }

        entity.Text = answerDto.Text;
        entity.IsCorrect = answerDto.IsCorrect;
        entity.QuestionId = answerDto.QuestionId;

        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Ответ с id {AnswerId} успешно обновлён.", answerDto.Id);
    }

    public async Task DeleteAsync(int id)
    {
        logger.LogInformation("Удаление ответа с id {AnswerId}.", id);

        var entity = await appDbContext.Answers.FirstOrDefaultAsync(a => a.Id == id);

        if (entity is null)
        {
            logger.LogWarning("Попытка удаления несуществующего ответа с id {AnswerId}.", id);
            throw new EntityNotFoundException("Ответ не найден.");
        }

        appDbContext.Answers.Remove(entity);
        await appDbContext.SaveChangesAsync();
        logger.LogInformation("Ответ с id {AnswerId} успешно удалён.", id);
    }
}
