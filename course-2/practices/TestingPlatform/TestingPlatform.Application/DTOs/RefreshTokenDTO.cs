namespace TestingPlatform.Application.DTOs;

public class RefreshTokenDTO
{
    public UserDTO User { get; set; } = new();
    public DateTime Expires { get; set; }
}
