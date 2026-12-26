using university_schedule_api.DTOs.Common;
using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Access;

public record PermissionDto(int Id, string Name, string Description) : IDto
{
    /// <summary>The scopes a personal right of this permission may have.</summary>
    public IReadOnlyList<PermissionScope> AllowedScopes { get; init; } = [];
}
