namespace UniversityManagement.Api.DTOs.Curricula;

/// <summary>The students of the group, saying who is in which subgroup of these classes.</summary>
public record SubgroupListDto(
    int TeachingAssignmentId, byte Subgroup, bool CanEdit, IReadOnlyList<SubgroupStudentDto> Students);
