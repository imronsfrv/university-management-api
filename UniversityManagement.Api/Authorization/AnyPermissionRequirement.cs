using Microsoft.AspNetCore.Authorization;

namespace UniversityManagement.Api.Authorization;

public record AnyPermissionRequirement(IReadOnlyList<string> Permissions) : IAuthorizationRequirement;
