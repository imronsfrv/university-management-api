using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Access;

public record PermissionDto(int Id, string Name, string Description) : IDto
{
    /// <summary>The scopes a personal right of this permission may have.</summary>
    public IReadOnlyList<PermissionScope> AllowedScopes { get; init; } = [];
}
