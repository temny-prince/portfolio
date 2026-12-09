using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Extensions;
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

    [HttpGet("manage")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> GetTestsForManager([FromQuery] bool? isPublic = null, [FromQuery] List<int>? groupIds = null, [FromQuery] List<int>? studentIds = null)
    {
        var tests = await testRepository.GetAllAsync(
            isPublic,
            groupIds ?? new List<int>(),
            studentIds ?? new List<int>());

        return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
    }

    [HttpGet("available")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetTestsForStudent()
    {
        var studentId = HttpContext.TryGetUserId();
        var tests = await testRepository.GetAllAsync(true, new List<int>(), new List<int> { studentId });

        return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTestById(int id)
    {
        var test = await testRepository.GetByIdAsync(id);
        return Ok(mapper.Map<TestResponse>(test));
    }

    [HttpGet("student/{id:int}")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetTestForStudentById(int id)
    {
        var studentId = HttpContext.TryGetUserId();
        var test = await testRepository.GetForStudentByIdAsync(id, studentId);
        return Ok(mapper.Map<TestResponse>(test));
    }

    [HttpPost]
    [Authorize(Roles = "Manager")]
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
            Students = request.Students
                .Where(id => id > 0)
                .Select(id => new StudentDTO { Id = id })
                .ToList(),
            Groups = request.Groups
                .Where(id => id > 0)
                .Select(id => new GroupDTO { Id = id })
                .ToList(),
            Courses = request.Courses
                .Where(id => id > 0)
                .Select(id => new CourseDTO { Id = id })
                .ToList(),
            Projects = request.Projects
                .Where(id => id > 0)
                .Select(id => new ProjectDTO { Id = id })
                .ToList(),
            Directions = request.Directions
                .Where(id => id > 0)
                .Select(id => new DirectionDTO { Id = id })
                .ToList()
        };

        dto.CreatedAt = DateTimeOffset.UtcNow;

        var testId = await testRepository.CreateAsync(dto);
        return StatusCode(StatusCodes.Status201Created, new { Id = testId });
    }

    [HttpPut]
    [Authorize(Roles = "Manager")]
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
            Students = request.Students
                .Where(id => id > 0)
                .Select(id => new StudentDTO { Id = id })
                .ToList(),
            Groups = request.Groups
                .Where(id => id > 0)
                .Select(id => new GroupDTO { Id = id })
                .ToList(),
            Courses = request.Courses
                .Where(id => id > 0)
                .Select(id => new CourseDTO { Id = id })
                .ToList(),
            Projects = request.Projects
                .Where(id => id > 0)
                .Select(id => new ProjectDTO { Id = id })
                .ToList(),
            Directions = request.Directions
                .Where(id => id > 0)
                .Select(id => new DirectionDTO { Id = id })
                .ToList()
        };

        await testRepository.UpdateAsync(dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> DeleteTest(int id)
    {
        await testRepository.DeleteAsync(id);
        return NoContent();
    }
}
