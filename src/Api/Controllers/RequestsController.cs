using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RequestsController : ControllerBase
{
    private readonly AssistanceRequestService _service;

    // temp - replace by the logged in user id once login exists
    private static readonly Guid TempUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public RequestsController(AssistanceRequestService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Submit(CreateAssistanceRequestDto dto)
    {
        try
        {
            var created = await _service.SubmitAsync(dto, TempUserId);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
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
        return request is null ? NotFound() : Ok(request);
    }

    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        var requests = await _service.GetByUserAsync(TempUserId);
        return Ok(requests);
    }
}