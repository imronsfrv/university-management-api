using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Grading;

/// <param name="Subgroup">Empty when the whole group is graded.</param>
/// <param name="Attempt">1 for the first time, 2 and 3 for the retakes.</param>
/// <param name="ClosedAt">Filled in once the statement is closed.</param>
public record AssessmentDto(
    int Id,
    int TeachingAssignmentId,
    AssessmentKind Kind,
    string Name,
    DateOnly Date,
    byte Attempt,
    int ControlFormId,
    string ControlFormName,
    bool IsPassFail,
    int SubjectId,
    string SubjectName,
    int GroupId,
    string GroupName,
    byte? Subgroup,
    int TeacherId,
    string TeacherName,
    int SemesterId,
    DateTime? ClosedAt,
    bool HasGrades,
    bool HasRetake) : ResourceDto(Id)
{
    public AssessmentActionsDto Grading { get; init; } = AssessmentActionsDto.None;
}
