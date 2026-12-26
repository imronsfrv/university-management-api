using university_schedule_api.DTOs.Grading;

namespace university_schedule_api.DTOs.Reports;

/// <summary>The table of final results of a group: students by subjects of one semester.</summary>
public record GroupGradesDto(
    int GroupId,
    string GroupName,
    string FacultyName,
    string SpecialtyCode,
    string SpecialtyName,
    int Course,
    string AcademicYearName,
    byte SemesterNumber,
    IReadOnlyList<GroupGradesSubjectDto> Subjects,
    IReadOnlyList<GroupGradesStudentDto> Students,
    GradeTotalsDto Totals);
