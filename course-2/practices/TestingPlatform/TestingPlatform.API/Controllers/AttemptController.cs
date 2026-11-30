using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Requests.Attempt;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttemptsController(IAttemptRepository attemptRepository, IMapper mapper) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateAttempt([FromBody] CreateAttemptRequest request)
    {
        var dto = mapper.Map<AttemptDTO>(request);
        var attemptId = await attemptRepository.CreateAsync(dto);
        return StatusCode(StatusCodes.Status201Created, new { Id = attemptId });
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAttempt([FromBody] UpdateAttemptRequest request)
    {
        var dto = mapper.Map<AttemptDTO>(request);
        await attemptRepository.UpdateAsync(dto);
        return Ok();
    }
}
