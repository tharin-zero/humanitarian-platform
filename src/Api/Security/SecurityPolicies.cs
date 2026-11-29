using Microsoft.AspNetCore.Authorization;

namespace Api.Security;

/// <summary>
/// Central names and definitions for the API's role-based permission matrix.
/// Keep endpoint authorization policies here rather than duplicating role strings.
/// </summary>
public static class SecurityPolicies
{
    public const string Authenticated = "Authenticated";
    public const string CoordinatorOrAdmin = "CoordinatorOrAdmin";
    public const string AdminOnly = "AdminOnly";

    public static void Configure(AuthorizationOptions options)
    {
        options.AddPolicy(Authenticated, policy =>
            policy.RequireAuthenticatedUser());

        options.AddPolicy(CoordinatorOrAdmin, policy =>
            policy.RequireAuthenticatedUser()
                  .RequireRole("Coordinator", "Admin"));

        options.AddPolicy(AdminOnly, policy =>
            policy.RequireAuthenticatedUser()
                  .RequireRole("Admin"));
    }
}
