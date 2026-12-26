using Microsoft.AspNetCore.Authorization;

namespace university_schedule_api.Authorization;

public record AnyPermissionRequirement(IReadOnlyList<string> Permissions) : IAuthorizationRequirement;
