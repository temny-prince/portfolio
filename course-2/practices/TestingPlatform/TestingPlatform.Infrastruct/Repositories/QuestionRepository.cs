using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastruct.Data;
using TestingPlatform.Infrastruct.Exceptions;

namespace TestingPlatform.Infrastruct.Repositories;

public class QuestionRepository(AppDbContext appDbContext, IMapper mapper) : IQuestionRepository
{
    public async Task<IEnumerable<QuestionDTO>> GetAllAsync()
    {
        var questions = await appDbContext.Questions
            .AsNoTracking()
            .Include(q => q.Answers)
            .ToListAsync();

        return mapper.Map<IEnumerable<QuestionDTO>>(questions);
    }

    public async Task<QuestionDTO> GetByIdAsync(int id)
    {
        var question = await appDbContext.Questions
            .AsNoTracking()
            .Include(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (question is null)
            throw new EntityNotFoundException("Вопрос не найден.");

        return mapper.Map<QuestionDTO>(question);
    }

    public async Task<int> CreateAsync(QuestionDTO questionDto)
    {
        var question = mapper.Map<Question>(questionDto);

        var result = await appDbContext.Questions.AddAsync(question);
        await appDbContext.SaveChangesAsync();

        return result.Entity.Id;
    }

    public async Task UpdateAsync(QuestionDTO questionDto)
    {
        var question = await appDbContext.Questions
            .FirstOrDefaultAsync(q => q.Id == questionDto.Id);

        if (question is null)
            throw new EntityNotFoundException("Вопрос не найден.");

        question.Text = questionDto.Text;
        question.Number = questionDto.Number;
        question.Description = questionDto.Description;
        question.AnswerType = questionDto.AnswerType;
        question.IsScoring = questionDto.IsScoring;
        question.MaxScore = questionDto.MaxScore;
        question.TestId = questionDto.TestId;

        await appDbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var question = await appDbContext.Questions
            .FirstOrDefaultAsync(q => q.Id == id);

        if (question is null)
            throw new EntityNotFoundException("Вопрос не найден.");

        appDbContext.Questions.Remove(question);
        await appDbContext.SaveChangesAsync();
    }
}
