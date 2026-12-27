using Microsoft.AspNetCore.Authorization;

namespace UniversityManagement.Api.Authorization;

public record PermissionRequirement(string Permission, bool Scoped) : IAuthorizationRequirement;
