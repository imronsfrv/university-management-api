namespace UniversityManagement.Api.DTOs.Access;

/// <summary>Which records the permission covers: all, those of some faculties, or own ones.</summary>
public record CurrentPermissionDto(string Name, bool All, IReadOnlyList<int> FacultyIds, bool Own);
