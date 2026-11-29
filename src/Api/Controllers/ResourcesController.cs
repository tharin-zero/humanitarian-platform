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
[Route("api/resources")]
public sealed class ResourcesController : ControllerBase
{
    private readonly Phase3ManagementService _service;
    public ResourcesController(Phase3ManagementService service) => _service = service;
    private bool Actor(out Guid id) => User.TryGetUserId(out id);

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] ResourceCategory? category, [FromQuery] bool lowStockOnly = false)
    {
        if (!Actor(out _)) return Unauthorized();
        return Ok(await _service.GetResourcesAsync(category, lowStockOnly));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        if (!Actor(out _)) return Unauthorized();
        var result = await _service.GetResourceAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
    public async Task<IActionResult> Create(CreateResourceDto dto)
    {
        if (!Actor(out var actor)) return Unauthorized();
        try { var result = await _service.CreateResourceAsync(dto, actor); return CreatedAtAction(nameof(Get), new { id = result.Id }, result); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
    public async Task<IActionResult> Update(Guid id, UpdateResourceDto dto)
    {
        if (!Actor(out var actor)) return Unauthorized();
        try { var result = await _service.UpdateResourceAsync(id, dto, actor); return result is null ? NotFound() : Ok(result); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = SecurityPolicies.AdminOnly)]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (!Actor(out var actor)) return Unauthorized();
        try { return await _service.DeleteResourceAsync(id, actor) ? NoContent() : NotFound(); }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPost("{id:guid}/adjustments")]
    [Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
    public async Task<IActionResult> Adjust(Guid id, ResourceStockOperationDto dto)
    {
        if (!Actor(out var actor)) return Unauthorized();
        try { var result = await _service.AdjustStockAsync(id, dto, actor); return result is null ? NotFound() : Ok(result); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }

    [HttpPost("{id:guid}/replenishments")]
    [Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
    public async Task<IActionResult> Replenish(Guid id, ResourceStockOperationDto dto)
    {
        if (!Actor(out var actor)) return Unauthorized();
        try { var result = await _service.ReplenishAsync(id, dto, actor); return result is null ? NotFound() : Ok(result); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }

    [HttpPost("{id:guid}/dispatches")]
    [Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
    public async Task<IActionResult> Dispatch(Guid id, DispatchResourceDto dto)
    {
        if (!Actor(out var actor)) return Unauthorized();
        try { var result = await _service.DispatchAsync(id, dto, actor); return result is null ? NotFound() : Ok(result); }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpGet("{id:guid}/movements")]
    [Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
    public async Task<IActionResult> Movements(Guid id)
    {
        if (!Actor(out _)) return Unauthorized();
        return Ok(await _service.GetMovementsAsync(id));
    }
}
