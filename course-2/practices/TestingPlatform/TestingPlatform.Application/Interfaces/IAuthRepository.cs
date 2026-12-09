using TestingPlatform.Application.DTOs;

namespace TestingPlatform.Application.Interfaces;

public interface IAuthRepository
{
    Task<UserDTO> AuthorizeUser(UserLoginDto userLoginDto);
}
