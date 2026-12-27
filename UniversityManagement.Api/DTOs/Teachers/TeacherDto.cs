using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Teachers;

/// <summary>
/// The work card. A single teacher also comes with <see cref="Personal"/> (null without the right to
/// it) and <see cref="Access"/>.
/// </summary>
public record TeacherDto(
    int Id,
    string LastName,
    string FirstName,
    string? MiddleName,
    int DepartmentId,
    string DepartmentName,
    int FacultyId,
    string FacultyName,
    int PositionId,
    string PositionName,
    decimal Rate,
    string? Specialization,
    string? AcademicDegree,
    string? AcademicTitle,
    string? Phone,
    string? Email) : ResourceDto(Id)
{
    public TeacherPersonalDto? Personal { get; init; }
    public TeacherAccessDto? Access { get; init; }
}
