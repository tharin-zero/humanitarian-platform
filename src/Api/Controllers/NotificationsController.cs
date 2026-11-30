using Api.Security;
using Application.DTOs;
using Application.Services;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/notifications")]
public class NotificationsController : ControllerBase
{
    private static readonly Regex E164PhoneNumber =
        new(@"^\+[1-9]\d{7,14}$", RegexOptions.Compiled);

    private readonly NotificationService _service;
    private readonly AppDbContext _db;

    public NotificationsController(NotificationService service, AppDbContext db)
    {
        _service = service;
        _db = db;
    }

    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        if (!User.TryGetUserId(out var userId))
            return Unauthorized();

        return Ok(await _service.GetMineAsync(userId));
    }

    [HttpGet("preferences")]
    public async Task<IActionResult> GetPreferences()
    {
        if (!User.TryGetUserId(out var userId))
            return Unauthorized();

        var user = await _db.Users.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == userId && x.IsActive);

        if (user is null)
            return NotFound();

        return Ok(ToPreferences(user));
    }

    [HttpPut("preferences")]
    public async Task<IActionResult> UpdatePreferences(
        [FromBody] UpdateNotificationPreferencesDto dto)
    {
        if (!User.TryGetUserId(out var userId))
            return Unauthorized();

        var user = await _db.Users
            .SingleOrDefaultAsync(x => x.Id == userId && x.IsActive);

        if (user is null)
            return NotFound();

        if (dto.SmsEnabled && string.IsNullOrWhiteSpace(user.PhoneNumber))
        {
            return BadRequest(new
            {
                message = "Add a phone number before enabling SMS notifications."
            });
        }

        user.EmailNotificationsEnabled = dto.EmailEnabled;
        user.SmsNotificationsEnabled = dto.SmsEnabled;
        user.RequestStatusNotificationsEnabled = dto.RequestStatusEnabled;

        await _db.SaveChangesAsync();

        return Ok(ToPreferences(user));
    }

    [HttpPut("phone")]
    public async Task<IActionResult> UpdatePhoneNumber(
        [FromBody] UpdateNotificationPhoneDto dto)
    {
        if (!User.TryGetUserId(out var userId))
            return Unauthorized();

        var user = await _db.Users
            .SingleOrDefaultAsync(x => x.Id == userId && x.IsActive);

        if (user is null)
            return NotFound();

        var phoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber)
            ? null
            : dto.PhoneNumber.Trim();

        if (phoneNumber is not null && !E164PhoneNumber.IsMatch(phoneNumber))
        {
            return BadRequest(new
            {
                message = "Phone number must use international E.164 format, for example +94771234567."
            });
        }

        if (phoneNumber is null && user.SmsNotificationsEnabled)
        {
            return BadRequest(new
            {
                message = "Disable SMS notifications before removing your phone number."
            });
        }

        user.PhoneNumber = phoneNumber;
        await _db.SaveChangesAsync();

        return Ok(ToPreferences(user));
    }

    private static NotificationPreferencesDto ToPreferences(Domain.Entities.User user) =>
        new(
            user.EmailNotificationsEnabled,
            user.SmsNotificationsEnabled,
            !string.IsNullOrWhiteSpace(user.PhoneNumber),
            user.RequestStatusNotificationsEnabled);
}
