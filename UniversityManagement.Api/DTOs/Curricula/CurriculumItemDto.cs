using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Curricula;

/// <summary><c>Course</c> follows from the semester; <c>TotalHours</c> is the sum of <c>Hours</c>.</summary>
public record CurriculumItemDto(
    int Id,
    int CurriculumId,
    int SubjectId,
    string SubjectName,
    byte Semester,
    int Course,
    int ControlFormId,
    string ControlFormName,
    bool HasCoursework,
    CurriculumHours Hours) : ResourceDto(Id)
{
    public int TotalHours => Hours.Total();
}
