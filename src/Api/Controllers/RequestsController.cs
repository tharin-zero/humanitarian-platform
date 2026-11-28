
using System.IdentityModel.Tokens.Jwt;
using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class RequestsController : ControllerBase
{
    private readonly AssistanceRequestService _service;

    public RequestsController(AssistanceRequestService service)
    {
        _service = service;
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        var claim = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        return Guid.TryParse(claim, out userId);
    }

    [HttpPost]
    public async Task<IActionResult> Submit(CreateAssistanceRequestDto dto)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        try
        {
            var created = await _service.SubmitAsync(dto, userId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                AssistanceRequestResponseDto.From(created));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var request = await _service.GetByIdAsync(id);

        if (request is null)
            return NotFound();

        var isStaff =
            User.IsInRole("Coordinator") ||
            User.IsInRole("Admin");

        if (!isStaff && request.RequestedByUserId != userId)
            return Forbid();

        return Ok(AssistanceRequestResponseDto.From(request));
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Coordinator,Admin")]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        ChangeStatusDto dto)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        try
        {
            var updated = await _service.ChangeStatusAsync(
                id,
                dto.Status,
                userId);

            if (updated is null)
                return NotFound();

            return Ok(AssistanceRequestResponseDto.From(updated));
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

    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var requests = await _service.GetByUserAsync(userId);

        return Ok(requests.Select(
            r => AssistanceRequestResponseDto.From(r)));
    }
}
