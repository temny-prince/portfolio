using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Extensions;
using TestingPlatform.API.Requests.Attempt;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Student")]
public class AttemptsController(IAttemptRepository attemptRepository, IMapper mapper) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateAttempt([FromBody] CreateAttemptRequest request)
    {
        var studentId = HttpContext.TryGetUserId();

        var dto = mapper.Map<AttemptDTO>(request);
        dto.StudentId = studentId;

        var attemptId = await attemptRepository.CreateAsync(dto);
        return StatusCode(StatusCodes.Status201Created, new { Id = attemptId });
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAttempt([FromBody] UpdateAttemptRequest request)
    {
        var studentId = HttpContext.TryGetUserId();

        var dto = mapper.Map<AttemptDTO>(request);
        dto.StudentId = studentId;

        await attemptRepository.UpdateAsync(dto);
        return Ok();
    }
}
