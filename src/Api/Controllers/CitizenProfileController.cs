using System.ComponentModel.DataAnnotations;
using Api.Security;
using Application.DTOs;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Authorize(Roles = "Citizen")]
[Route("api/users/me")]
public sealed class CitizenProfileController : ControllerBase
{
    private readonly AppDbContext _db;

    public CitizenProfileController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetMine()
    {
        if (!User.TryGetUserId(out var userId))
            return Unauthorized();

        var user = await _db.Users.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == userId && x.IsActive);

        return user is null ? NotFound() : Ok(ToDto(user));
    }

    [HttpPut]
    public async Task<IActionResult> UpdateMine([FromBody] UpdateCitizenProfileDto dto)
    {
        if (!User.TryGetUserId(out var userId))
            return Unauthorized();

        var fullName = dto.FullName?.Trim();
        var email = dto.Email?.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 120)
            return BadRequest(new { message = "Full name is required and cannot exceed 120 characters." });

        if (string.IsNullOrWhiteSpace(email) ||
            email.Length > 256 ||
            !new EmailAddressAttribute().IsValid(email))
            return BadRequest(new { message = "A valid email address of at most 256 characters is required." });

        var user = await _db.Users
            .SingleOrDefaultAsync(x => x.Id == userId && x.IsActive);

        if (user is null)
            return NotFound();

        var emailInUse = await _db.Users.AnyAsync(x => x.Id != userId && x.Email == email);
        if (emailInUse)
            return Conflict(new { message = "An account with this email already exists." });

        user.FullName = fullName;
        user.Email = email;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "The email address is already in use." });
        }

        return Ok(ToDto(user));
    }

    private static CitizenProfileDto ToDto(Domain.Entities.User user) =>
        new(user.Id, user.FullName, user.Email, user.PhoneNumber,
            user.Role.ToString(), user.CreatedAt);
}
