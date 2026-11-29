using System.IdentityModel.Tokens.Jwt;
using Infrastructure.AI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize(Roles = "Coordinator,Admin")]
[Route("api/decision-support")]
public class DecisionSupportController : ControllerBase
{
    private readonly Phase6DecisionSupportService _service;
    public DecisionSupportController(Phase6DecisionSupportService service) => _service = service;
    private bool TryActor(out Guid id) => Guid.TryParse(User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out id);

    [HttpGet("requests/{requestId:guid}/duplicates")]
    public async Task<IActionResult> Duplicates(Guid requestId)
    {
        if (!TryActor(out var actor)) return Unauthorized();
        try { return Ok(await _service.FindDuplicates(requestId, actor)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }

    [HttpGet("requests/{requestId:guid}/resource-matches")]
    public async Task<IActionResult> ResourceMatches(Guid requestId, [FromQuery] int quantity = 1)
    {
        if (!TryActor(out var actor)) return Unauthorized();
        try { return Ok(await _service.MatchResources(requestId, actor, quantity)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentOutOfRangeException ex) { return BadRequest(new { message = ex.Message }); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }

    [HttpGet("demand-forecast")]
    public async Task<IActionResult> Forecast([FromQuery] Guid? crisisEventId, [FromQuery] int days = 30)
    {
        if (!TryActor(out var actor)) return Unauthorized();
        try { return Ok(await _service.Forecast(actor, crisisEventId, days)); }
        catch (ArgumentOutOfRangeException ex) { return BadRequest(new { message = ex.Message }); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }

    [HttpPost("suspicious-activity/scan")]
    public async Task<IActionResult> Scan()
    {
        if (!TryActor(out var actor)) return Unauthorized();
        try { return Ok(await _service.ScanSuspiciousActivity(actor)); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }

    [HttpGet("translations/{phraseKey}")]
    public async Task<IActionResult> Translate(string phraseKey, [FromQuery] string language)
    {
        if (!TryActor(out var actor)) return Unauthorized();
        try { return Ok(await _service.TranslatePhrase(actor, phraseKey, language)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }
}
