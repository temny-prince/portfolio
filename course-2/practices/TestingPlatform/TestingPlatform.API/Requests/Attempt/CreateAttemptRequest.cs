using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.API.Requests.Attempt;

public class CreateAttemptRequest
{
    [Required]
    public int TestId { get; set; }

    [Required]
    public int StudentId { get; set; }
}
