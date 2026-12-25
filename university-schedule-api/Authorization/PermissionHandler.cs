using Microsoft.AspNetCore.Authorization;
using university_schedule_api.Services.Access.Permissions;

namespace university_schedule_api.Authorization;

public class PermissionHandler(ICurrentAccess current) : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (current.User?.Find(requirement.Permission) is { } access && (access.All || requirement.Scoped))
        {
            current.Grant(access);
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
