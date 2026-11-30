using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.API.Requests.Attempt;

public class UpdateAttemptRequest
{
    [Required]
    public int Id { get; set; }

    [Required]
    public int StudentId { get; set; }
}
