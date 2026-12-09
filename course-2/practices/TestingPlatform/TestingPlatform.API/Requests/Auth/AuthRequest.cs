using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.API.Requests.Auth;

public class AuthRequest
{
    [Required]
    public string Login { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
