
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class AuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokens;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        ITokenService tokens,
        ILogger<AuthService> logger)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokens = tokens;
        _logger = logger;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(dto.FullName) || dto.FullName.Trim().Length > 120)
            throw new ArgumentException("Full name is required and cannot exceed 120 characters.");

        if (string.IsNullOrWhiteSpace(email) ||
            !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email) ||
            email.Length > 256)
            throw new ArgumentException("A valid email address of at most 256 characters is required.");

        if (string.IsNullOrEmpty(dto.Password) || dto.Password.Length < 8 || dto.Password.Length > 128)
            throw new ArgumentException("Password must be between 8 and 128 characters.");

        if (await _users.GetByEmailAsync(email) is not null)
            throw new InvalidOperationException("An account with this email already exists.");

        // Self-registration always creates a Citizen.
        // Coordinator and Admin roles are assigned by an Admin.
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName.Trim(),
            Email = email,
            PasswordHash = _passwordHasher.Hash(dto.Password),
            Role = UserRole.Citizen,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _users.AddAsync(user);

        _logger.LogInformation(
            "User account registered successfully. UserId: {UserId}, Role: {Role}",
            user.Id,
            user.Role);

        return ToResponse(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email);

        // Use the same response for unknown email, wrong password,
        // and disabled accounts to prevent account enumeration.
        if (user is null ||
            !user.IsActive ||
            string.IsNullOrEmpty(dto.Password) ||
            !_passwordHasher.Verify(dto.Password, user.PasswordHash))
        {
            _logger.LogWarning(
                "Login attempt failed. Reason: Invalid credentials or inactive account.");

            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        _logger.LogInformation(
            "User logged in successfully. UserId: {UserId}, Role: {Role}",
            user.Id,
            user.Role);

        return ToResponse(user);
    }

    private AuthResponseDto ToResponse(User user)
    {
        var (token, expiresAtUtc) = _tokens.CreateToken(user);

        return new AuthResponseDto(
            token,
            expiresAtUtc,
            user.Id,
            user.FullName,
            user.Role.ToString());
    }
}
