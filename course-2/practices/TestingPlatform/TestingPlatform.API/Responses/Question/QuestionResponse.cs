using TestingPlatform.Domain.Models.Enums;

namespace TestingPlatform.API.Responses.Question;

public class QuestionResponse
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public int Number { get; set; }
    public string? Description { get; set; }
    public AnswerType AnswerType { get; set; }
    public bool IsScoring { get; set; }
    public int? MaxScore { get; set; }
    public int TestId { get; set; }
}
