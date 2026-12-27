namespace UniversityManagement.Api.DTOs.Curricula;

/// <param name="Subgroup">Empty while the student is in neither subgroup.</param>
public record SubgroupStudentDto(int StudentId, string StudentName, byte? Subgroup);
