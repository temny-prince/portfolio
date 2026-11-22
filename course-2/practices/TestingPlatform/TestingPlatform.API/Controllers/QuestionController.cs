using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Requests.Question;
using TestingPlatform.API.Responses.Question;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionsController(IQuestionRepository questionRepository, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetQuestions()
    {
        var questions = await questionRepository.GetAllAsync();
        return Ok(mapper.Map<IEnumerable<QuestionResponse>>(questions));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetQuestionById(int id)
    {
        var question = await questionRepository.GetByIdAsync(id);
        return Ok(mapper.Map<QuestionResponse>(question));
    }

    [HttpPost]
    public async Task<IActionResult> CreateQuestion([FromBody] CreateQuestionRequest request)
    {
        var dto = new QuestionDTO
        {
            Text = request.Text,
            Number = request.Number,
            Description = request.Description,
            AnswerType = request.AnswerType,
            IsScoring = request.IsScoring,
            MaxScore = request.MaxScore,
            TestId = request.TestId
        };

        var id = await questionRepository.CreateAsync(dto);
        return StatusCode(StatusCodes.Status201Created, new { Id = id });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateQuestion([FromBody] UpdateQuestionRequest request)
    {
        var dto = new QuestionDTO
        {
            Id = request.Id,
            Text = request.Text,
            Number = request.Number,
            Description = request.Description,
            AnswerType = request.AnswerType,
            IsScoring = request.IsScoring,
            MaxScore = request.MaxScore,
            TestId = request.TestId
        };

        await questionRepository.UpdateAsync(dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteQuestion(int id)
    {
        await questionRepository.DeleteAsync(id);
        return NoContent();
    }
}
