
using System.IdentityModel.Tokens.Jwt;
using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize(Roles = "Coordinator,Admin")]
[Route("api/requests/{requestId:guid}/ai-review")]
public class AiReviewController : ControllerBase
{
    private readonly AiReviewService _service;

    public AiReviewController(AiReviewService service)
    {
        _service = service;
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        var claim = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        return Guid.TryParse(claim, out userId);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Guid requestId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        try
        {
            var recommendation = await _service.RequestReviewAsync(
                requestId, userId);

            if (recommendation is null)
                return NotFound();

            return CreatedAtAction(
                nameof(GetLatest),
                new { requestId },
                AiRecommendationResponseDto.From(recommendation));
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

    [HttpGet]
    public async Task<IActionResult> GetLatest(Guid requestId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        try
        {
            var recommendation = await _service.GetLatestAsync(
                requestId, userId);

            if (recommendation is null)
                return NotFound();

            return Ok(AiRecommendationResponseDto.From(recommendation));
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpPost("decision")]
    public async Task<IActionResult> Decide(
        Guid requestId,
        ReviewRecommendationDto dto)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        try
        {
            var recommendation = await _service.ReviewLatestAsync(
                requestId,
                userId,
                dto.Decision,
                dto.FinalUrgency,
                dto.Reason);

            if (recommendation is null)
                return NotFound();

            return Ok(AiRecommendationResponseDto.From(recommendation));
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
