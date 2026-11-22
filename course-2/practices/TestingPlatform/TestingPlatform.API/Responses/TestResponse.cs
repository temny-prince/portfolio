using TestingPlatform.Application.DTOs;
using TestingPlatform.Domain.Models.Enums;

namespace TestingPlatform.API.Responses;

public class TestResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsRepeatable { get; set; }
    public TestType Type { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset PublishedAt { get; set; }
    public DateTimeOffset Deadline { get; set; }
    public int? DurationMinutes { get; set; }
    public bool IsPublic { get; set; }
    public int? PassingScore { get; set; }
    public int? MaxAttempts { get; set; }

    public List<StudentDTO> Students { get; set; } = new();
    public List<GroupDTO> Groups { get; set; } = new();
    public List<CourseDTO> Courses { get; set; } = new();
    public List<ProjectDTO> Projects { get; set; } = new();
    public List<DirectionDTO> Directions { get; set; } = new();
}
