using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Requests.Test;
using TestingPlatform.API.Responses;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestsController(ITestRepository testRepository, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetTests([FromQuery] bool? isPublic = null, [FromQuery] List<int>? groupIds = null, [FromQuery] List<int>? studentIds = null)
    {
        var tests = await testRepository.GetAllAsync(
            isPublic,
            groupIds ?? new List<int>(),
            studentIds ?? new List<int>());

        return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTestById(int id)
    {
        var test = await testRepository.GetByIdAsync(id);
        return Ok(mapper.Map<TestResponse>(test));
    }

    [HttpPost]
    public async Task<IActionResult> CreateTest([FromBody] CreateTestRequest request)
    {
        var dto = new TestDTO
        {
            Title = request.Title,
            Description = request.Description,
            IsRepeatable = request.IsRepeatable,
            Type = request.Type,
            PublishedAt = request.PublishedAt,
            Deadline = request.Deadline,
            DurationMinutes = request.DurationMinutes,
            IsPublic = request.IsPublic,
            PassingScore = request.PassingScore,
            MaxAttempts = request.MaxAttempts,
            Students = new List<StudentDTO>(),
            Groups = new List<GroupDTO>(),
            Courses = new List<CourseDTO>(),
            Projects = new List<ProjectDTO>(),
            Directions = new List<DirectionDTO>()
        };

        var testId = await testRepository.CreateAsync(dto);
        return StatusCode(StatusCodes.Status201Created, new { Id = testId });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateTest([FromBody] UpdateTestRequest request)
    {
        var dto = new TestDTO
        {
            Id = request.Id,
            Title = request.Title,
            Description = request.Description,
            IsRepeatable = request.IsRepeatable,
            Type = request.Type,
            PublishedAt = request.PublishedAt,
            Deadline = request.Deadline,
            DurationMinutes = request.DurationMinutes,
            IsPublic = request.IsPublic,
            PassingScore = request.PassingScore,
            MaxAttempts = request.MaxAttempts,
            Students = new List<StudentDTO>(),
            Groups = new List<GroupDTO>(),
            Courses = new List<CourseDTO>(),
            Projects = new List<ProjectDTO>(),
            Directions = new List<DirectionDTO>()
        };

        await testRepository.UpdateAsync(dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTest(int id)
    {
        await testRepository.DeleteAsync(id);
        return NoContent();
    }
}
