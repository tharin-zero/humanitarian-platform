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
[Route("api/shelters")]
public sealed class SheltersController : ControllerBase
{
    private readonly Phase3ManagementService _service;
    public SheltersController(Phase3ManagementService service) => _service = service;
    private bool Actor(out Guid id) => User.TryGetUserId(out id);

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] bool includeUnavailable = false)
    {
        if (!Actor(out _)) return Unauthorized();
        return Ok(await _service.GetSheltersAsync(includeUnavailable && User.IsInRole("Coordinator") || includeUnavailable && User.IsInRole("Admin")));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        if (!Actor(out _)) return Unauthorized();
        var result = await _service.GetShelterAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
    public async Task<IActionResult> Create(CreateShelterDto dto)
    {
        if (!Actor(out var actor)) return Unauthorized();
        try { var result = await _service.CreateShelterAsync(dto, actor); return CreatedAtAction(nameof(Get), new { id = result.Id }, result); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
    public async Task<IActionResult> Update(Guid id, UpdateShelterDto dto)
    {
        if (!Actor(out var actor)) return Unauthorized();
        try { var result = await _service.UpdateShelterAsync(id, dto, actor); return result is null ? NotFound() : Ok(result); }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = SecurityPolicies.AdminOnly)]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (!Actor(out var actor)) return Unauthorized();
        try { return await _service.DeleteShelterAsync(id, actor) ? NoContent() : NotFound(); }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPatch("{id:guid}/availability")]
    [Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
    public async Task<IActionResult> Availability(Guid id, SetShelterAvailabilityDto dto)
    {
        if (!Actor(out var actor)) return Unauthorized();
        var current = await _service.GetShelterAsync(id);
        if (current is null) return NotFound();
        var update = new UpdateShelterDto {
            Name = current.Name, Address = current.Address, Latitude = current.Latitude, Longitude = current.Longitude,
            Capacity = current.Capacity, Availability = dto.Availability, WheelchairAccessible = current.WheelchairAccessible,
            Facilities = current.Facilities
        };
        try { return Ok(await _service.UpdateShelterAsync(id, update, actor)); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }
}
