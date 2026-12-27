namespace UniversityManagement.Api.DTOs.Curricula;

/// <summary>The planned hours of one teacher.</summary>
public record TeachingLoadDto(
    int TeacherId,
    string TeacherName,
    int DepartmentId,
    string DepartmentName,
    string PositionName,
    decimal Rate,
    TeachingLoadHours Hours);
