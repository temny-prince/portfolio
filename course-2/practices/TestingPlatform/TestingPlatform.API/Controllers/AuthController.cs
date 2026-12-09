using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TestingPlatform.API.Requests.Auth;
using TestingPlatform.API.Responses.Auth;
using TestingPlatform.API.Services;
using TestingPlatform.API.Settings;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    IAuthRepository authRepository,
    ITokenService tokenService,
    IRefreshTokenRepository refreshTokenRepository,
    IStudentRepository studentRepository,
    IMapper mapper,
    IOptions<JwtSettings> options) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Authorize([FromBody] AuthRequest request)
    {
        var loginDto = mapper.Map<UserLoginDto>(request);
        var user = await authRepository.AuthorizeUser(loginDto);
        var response = mapper.Map<AuthResponse>(user);

        var student = await studentRepository.GetStudentByUserId(user.Id);
        if (student is not null)
            response.Student = new TestingPlatform.API.Responses.StudentResponse
            {
                Id = student.Id,
                Phone = student.Phone,
                VkProfileLink = student.VkProfileLink,
                UserId = student.UserId
            };

        await tokenService.SetRefreshTokenAsync(HttpContext, user.Id);

        var accessToken = tokenService.CreateAccessToken(response);
        return Ok(new { AccessToken = accessToken });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        var refreshToken = tokenService.GetRefreshToken(HttpContext);
        if (string.IsNullOrWhiteSpace(refreshToken))
            return Unauthorized("Нет refresh токена");

        var refreshTokenDto = await refreshTokenRepository.RevokeTokenAsync(refreshToken);

        if (refreshTokenDto.Expires < DateTime.UtcNow)
            return Unauthorized();

        var authResponse = mapper.Map<AuthResponse>(refreshTokenDto.User);
        var student = await studentRepository.GetStudentByUserId(refreshTokenDto.User.Id);
        if (student is not null)
            authResponse.Student = new TestingPlatform.API.Responses.StudentResponse
            {
                Id = student.Id,
                Phone = student.Phone,
                VkProfileLink = student.VkProfileLink,
                UserId = student.UserId
            };

        await tokenService.SetRefreshTokenAsync(HttpContext, refreshTokenDto.User.Id);

        var accessToken = tokenService.CreateAccessToken(authResponse);
        return Ok(new { AccessToken = accessToken });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await tokenService.RemoveRefreshTokenAsync(HttpContext);
        return Ok();
    }
}
