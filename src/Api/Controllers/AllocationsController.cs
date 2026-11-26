using System.IdentityModel.Tokens.Jwt;
using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

// Allocation is staff-only. Citizens cannot place people or aid.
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

    private Guid CurrentUserId => Guid.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);

    [HttpGet]
    public async Task<IActionResult> List(Guid requestId)
    {
        var allocations = await _service.GetForRequestAsync(requestId);
        return Ok(allocations.Select(AllocationResponseDto.From));
    }

    [HttpPost("shelter")]
    public async Task<IActionResult> AllocateShelter(Guid requestId)
    {
        try
        {
            var allocation = await _service.AllocateShelterAsync(requestId, CurrentUserId);
            if (allocation is null)
                return NotFound();

            return Ok(AllocationResponseDto.From(allocation));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("resource")]
    public async Task<IActionResult> AllocateResource(Guid requestId)
    {
        try
        {
            var allocation = await _service.AllocateResourceAsync(requestId, CurrentUserId);
            if (allocation is null)
                return NotFound();

            return Ok(AllocationResponseDto.From(allocation));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
