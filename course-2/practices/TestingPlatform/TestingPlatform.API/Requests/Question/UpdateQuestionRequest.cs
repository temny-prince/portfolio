using System.ComponentModel.DataAnnotations;
using TestingPlatform.Domain.Models.Enums;

namespace TestingPlatform.API.Requests.Question;

public class UpdateQuestionRequest
{
    public int Id { get; set; }

    [Required]
    public string Text { get; set; } = string.Empty;

    [Required]
    public int Number { get; set; }

    public string? Description { get; set; }

    [Required]
    public AnswerType AnswerType { get; set; }

    public bool IsScoring { get; set; } = true;

    public int? MaxScore { get; set; }

    [Required]
    public int TestId { get; set; }
}
