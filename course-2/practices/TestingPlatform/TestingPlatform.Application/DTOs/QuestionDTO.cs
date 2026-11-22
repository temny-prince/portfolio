using TestingPlatform.Domain.Models.Enums;

namespace TestingPlatform.Application.DTOs;

public class QuestionDTO
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public int Number { get; set; }
    public string? Description { get; set; }
    public AnswerType AnswerType { get; set; }
    public bool IsScoring { get; set; } = true;
    public int? MaxScore { get; set; }
    public int TestId { get; set; }
    public List<AnswerDTO> Answers { get; set; } = new();
}
