using Api.Security;
using System.IdentityModel.Tokens.Jwt;
using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize(Policy = SecurityPolicies.AdminOnly)]
[Route("api/admin/users")]
public class AdminUsersController : ControllerBase
{
    private readonly AdminUserService _service;

    public AdminUsersController(AdminUserService service)
    {
        _service = service;
    }

    [HttpPatch("{id:guid}/role")]
    public async Task<IActionResult> ChangeRole(Guid id, ChangeUserRoleDto dto)
    {
        if (!User.TryGetUserId(out var actorId))
            return Unauthorized();

        try
        {
            var updated = await _service.ChangeRoleAsync(id, actorId, dto.Role);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
