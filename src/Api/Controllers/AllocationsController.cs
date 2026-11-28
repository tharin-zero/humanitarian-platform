
using System.IdentityModel.Tokens.Jwt;
using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize(Roles = "Coordinator,Admin")]
[Route("api/requests/{requestId:guid}/allocations")]
public class AllocationsController : ControllerBase
{
    private readonly AllocationService _service;

    public AllocationsController(AllocationService service)
    {
        _service = service;
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        var claim = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        return Guid.TryParse(claim, out userId);
    }

    [HttpGet]
    public async Task<IActionResult> List(Guid requestId)
    {
        if (!TryGetCurrentUserId(out _))
            return Unauthorized();

        var allocations = await _service.GetForRequestAsync(requestId);

        return Ok(allocations.Select(AllocationResponseDto.From));
    }

    [HttpPost("shelter")]
    public async Task<IActionResult> AllocateShelter(Guid requestId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        try
        {
            var allocation = await _service.AllocateShelterAsync(
                requestId, userId);

            if (allocation is null)
                return NotFound();

            return Ok(AllocationResponseDto.From(allocation));
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("resource")]
    public async Task<IActionResult> AllocateResource(Guid requestId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        try
        {
            var allocation = await _service.AllocateResourceAsync(
                requestId, userId);

            if (allocation is null)
                return NotFound();

            return Ok(AllocationResponseDto.From(allocation));
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
