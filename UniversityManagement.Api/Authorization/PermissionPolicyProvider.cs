using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using UniversityManagement.Api.Attributes;

namespace UniversityManagement.Api.Authorization;

/// <summary>Makes the policy of <see cref="RequirePermissionAttribute"/> from its name.</summary>
public class PermissionPolicyProvider(IOptions<AuthorizationOptions> options)
    : DefaultAuthorizationPolicyProvider(options)
{
    public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName.StartsWith(RequirePermissionAttribute.PolicyPrefix, StringComparison.Ordinal))
        {
            return Policy(policyName[RequirePermissionAttribute.PolicyPrefix.Length..], scoped: false);
        }

        if (policyName.StartsWith(RequireAnyPermissionAttribute.PolicyPrefix, StringComparison.Ordinal))
        {
            var permissions = policyName[RequireAnyPermissionAttribute.PolicyPrefix.Length..]
                .Split(RequireAnyPermissionAttribute.Separator);
            return Policy(new AnyPermissionRequirement(permissions));
        }

        return policyName.StartsWith(RequirePermissionAttribute.ScopedPolicyPrefix, StringComparison.Ordinal)
            ? Policy(policyName[RequirePermissionAttribute.ScopedPolicyPrefix.Length..], scoped: true)
            : base.GetPolicyAsync(policyName);
    }

    private static Task<AuthorizationPolicy?> Policy(string permission, bool scoped) =>
        Policy(new PermissionRequirement(permission, scoped));

    private static Task<AuthorizationPolicy?> Policy(IAuthorizationRequirement requirement) =>
        Task.FromResult<AuthorizationPolicy?>(new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddRequirements(requirement)
            .Build());
}
