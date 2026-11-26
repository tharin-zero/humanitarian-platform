using System.IdentityModel.Tokens.Jwt;
using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

// AI review is staff-only. Citizens cannot request or decide reviews.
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

    private Guid CurrentUserId => Guid.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);

    // Asks the AI for an urgency suggestion.
    [HttpPost]
    public async Task<IActionResult> Create(Guid requestId)
    {
        try
        {
            var recommendation = await _service.RequestReviewAsync(requestId, CurrentUserId);
            if (recommendation is null)
                return NotFound();

            return CreatedAtAction(nameof(GetLatest), new { requestId },
                AiRecommendationResponseDto.From(recommendation));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetLatest(Guid requestId)
    {
        var recommendation = await _service.GetLatestAsync(requestId);
        if (recommendation is null)
            return NotFound();

        return Ok(AiRecommendationResponseDto.From(recommendation));
    }

    // A human approves, overrides or rejects the latest suggestion.
    [HttpPost("decision")]
    public async Task<IActionResult> Decide(Guid requestId, ReviewRecommendationDto dto)
    {
        try
        {
            var recommendation = await _service.ReviewLatestAsync(
                requestId, CurrentUserId, dto.Decision, dto.FinalUrgency, dto.Reason);
            if (recommendation is null)
                return NotFound();

            return Ok(AiRecommendationResponseDto.From(recommendation));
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
