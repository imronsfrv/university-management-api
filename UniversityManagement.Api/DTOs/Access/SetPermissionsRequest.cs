namespace UniversityManagement.Api.DTOs.Access;

/// <summary>The full list of personal rights the user is to have.</summary>
public record SetPermissionsRequest(IReadOnlyList<PermissionAssignment> Permissions);
