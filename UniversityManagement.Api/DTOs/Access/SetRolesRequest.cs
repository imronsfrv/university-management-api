namespace UniversityManagement.Api.DTOs.Access;

/// <summary>The full list of roles the user is to have.</summary>
public record SetRolesRequest(IReadOnlyList<RoleAssignment> Roles);
