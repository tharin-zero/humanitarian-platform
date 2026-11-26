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

    // The user id comes from the signed JWT, never from the request body
    private Guid CurrentUserId => Guid.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);

    [HttpPost]
    public async Task<IActionResult> Submit(CreateAssistanceRequestDto dto)
    {
        try
        {
            var created = await _service.SubmitAsync(dto, CurrentUserId);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, AssistanceRequestResponseDto.From(created));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var request = await _service.GetByIdAsync(id);
        if (request is null)
            return NotFound();

        // Citizens may only see their own requests. Coordinators and Admins can see all.
        var isStaff = User.IsInRole("Coordinator") || User.IsInRole("Admin");
        if (!isStaff && request.RequestedByUserId != CurrentUserId)
            return Forbid();

        return Ok(AssistanceRequestResponseDto.From(request));
    }

    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        var requests = await _service.GetByUserAsync(CurrentUserId);
        return Ok(requests.Select(r => AssistanceRequestResponseDto.From(r)));
    }
}
