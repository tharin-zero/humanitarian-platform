using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class AuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokens;

    public AuthService(IUserRepository users, IPasswordHasher passwordHasher, ITokenService tokens)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokens = tokens;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(dto.FullName))
            throw new ArgumentException("Full name is required.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("A valid email address is required.");

        if (dto.Password.Length < 8)
            throw new ArgumentException("Password must be at least 8 characters.");

        if (await _users.GetByEmailAsync(email) is not null)
            throw new InvalidOperationException("An account with this email already exists.");

        // Self-registration always creates a Citizen. Coordinator and Admin roles are assigned by an Admin.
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
        return ToResponse(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email);

        // Same message for unknown email, wrong password or disabled account, so callers can't probe which accounts exist
        if (user is null || !user.IsActive || !_passwordHasher.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        return ToResponse(user);
    }

    private AuthResponseDto ToResponse(User user)
    {
        var (token, expiresAtUtc) = _tokens.CreateToken(user);
        return new AuthResponseDto(token, expiresAtUtc, user.Id, user.FullName, user.Role.ToString());
    }
}
