using Api.Security;

using System.IdentityModel.Tokens.Jwt;
using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Api.Controllers;

[ApiController]
[Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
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
        return User.TryGetUserId(out userId);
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
    public async Task<IActionResult> AllocateShelter(
        Guid requestId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] AllocateShelterDto? body = null)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        try
        {
            var allocation = await _service.AllocateShelterAsync(
                requestId, userId, body?.ShelterId, body?.Quantity);

            if (allocation is null)
                return NotFound();

            return Ok(AllocationResponseDto.From(allocation));
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("resource")]
    public async Task<IActionResult> AllocateResource(
        Guid requestId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] AllocateResourceDto? body = null)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        try
        {
            var allocation = await _service.AllocateResourceAsync(
                requestId, userId, body?.ResourceId, body?.Quantity);

            if (allocation is null)
                return NotFound();

            return Ok(AllocationResponseDto.From(allocation));
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
