using Api.Security;

using System.IdentityModel.Tokens.Jwt;
using Application.DTOs;
using Application.Services;
using Domain.Enums;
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
        return User.TryGetUserId(out userId);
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
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpGet]
    [Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
    public async Task<IActionResult> List(
        [FromQuery] string? status = null,
        [FromQuery] string? urgency = null,
        [FromQuery] Guid? crisisEventId = null,
        [FromQuery] string? aidNeeded = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25)
    {
        RequestStatus? parsedStatus = null;
        UrgencyLevel? parsedUrgency = null;
        ResourceCategory? parsedAid = null;

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse(status, ignoreCase: true, out RequestStatus value) || !Enum.IsDefined(value))
                return BadRequest(new { message = "Invalid request status." });
            parsedStatus = value;
        }

        if (!string.IsNullOrWhiteSpace(urgency))
        {
            if (!Enum.TryParse(urgency, ignoreCase: true, out UrgencyLevel value) || !Enum.IsDefined(value))
                return BadRequest(new { message = "Invalid urgency level." });
            parsedUrgency = value;
        }

        if (!string.IsNullOrWhiteSpace(aidNeeded))
        {
            if (!Enum.TryParse(aidNeeded, ignoreCase: true, out ResourceCategory value) || !Enum.IsDefined(value))
                return BadRequest(new { message = "Invalid aid type." });
            parsedAid = value;
        }

        try
        {
            return Ok(await _service.GetStaffPageAsync(
                parsedStatus, parsedUrgency, crisisEventId, parsedAid, page, pageSize));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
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
    [Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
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
            return Conflict(new { message = ex.Message });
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
