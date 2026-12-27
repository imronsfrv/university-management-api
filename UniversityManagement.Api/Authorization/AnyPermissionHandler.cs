using Microsoft.AspNetCore.Authorization;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Authorization;

public class AnyPermissionHandler(ICurrentAccess current) : AuthorizationHandler<AnyPermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, AnyPermissionRequirement requirement)
    {
        var found = requirement.Permissions
            .Select(permission => current.User?.Find(permission))
            .OfType<PermissionAccess>()
            .ToList();
        if (found.Count > 0)
        {
            current.Grant(found.Aggregate((all, access) => all.Union(access)));
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
