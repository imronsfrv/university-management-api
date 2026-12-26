using Microsoft.AspNetCore.Authorization;

namespace university_schedule_api.Authorization;

public record PermissionRequirement(string Permission, bool Scoped) : IAuthorizationRequirement;
