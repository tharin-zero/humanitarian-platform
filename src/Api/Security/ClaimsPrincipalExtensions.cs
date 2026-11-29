using System.Security.Claims;

namespace Api.Security;

/// <summary>Provides the single supported way to read the authenticated user's ID.
/// JWTs issued by this API use the standard "sub" claim.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public static bool TryGetUserId(this ClaimsPrincipal principal, out Guid userId)
    {
        userId = Guid.Empty;
        if (principal.Identity?.IsAuthenticated != true)
            return false;

        var subject = principal.FindFirst("sub")?.Value;
        return Guid.TryParse(subject, out userId);
    }
}
