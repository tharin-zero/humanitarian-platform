using Api.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Xunit;

namespace Domain.Tests;

public class SecurityPolicyTests
{
    [Fact]
    public async Task CoordinatorOrAdminPolicy_AllowsOnlyCoordinatorAndAdminRoles()
    {
        var policy = await GetPolicy(SecurityPolicies.CoordinatorOrAdmin);

        Assert.NotNull(policy);
        Assert.Contains(policy!.Requirements, r =>
            r is RolesAuthorizationRequirement roles &&
            roles.AllowedRoles.OrderBy(x => x).SequenceEqual(
                new[] { "Admin", "Coordinator" }));
    }

    [Fact]
    public async Task AdminOnlyPolicy_AllowsOnlyAdminRole()
    {
        var policy = await GetPolicy(SecurityPolicies.AdminOnly);

        Assert.NotNull(policy);
        Assert.Contains(policy!.Requirements, r =>
            r is RolesAuthorizationRequirement roles &&
            roles.AllowedRoles.SequenceEqual(new[] { "Admin" }));
    }

    [Fact]
    public async Task AuthenticatedPolicy_RequiresAuthenticatedUser()
    {
        var policy = await GetPolicy(SecurityPolicies.Authenticated);

        Assert.NotNull(policy);
        Assert.Contains(policy!.Requirements, r =>
            r is DenyAnonymousAuthorizationRequirement);
    }

    private static async Task<AuthorizationPolicy?> GetPolicy(string name)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthorization(SecurityPolicies.Configure);
        using var provider = services.BuildServiceProvider();
        var policyProvider = provider.GetRequiredService<IAuthorizationPolicyProvider>();
        return await policyProvider.GetPolicyAsync(name);
    }
}
