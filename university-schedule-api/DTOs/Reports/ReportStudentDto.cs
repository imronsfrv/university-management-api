using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Reports;

/// <summary>Whom a report is about; the group is the current or the last one.</summary>
public record ReportStudentDto(
    int Id,
    string Name,
    string StatusName,
    string GroupName,
    int Course,
    StudyForm StudyForm,
    string FacultyName,
    string SpecialtyCode,
    string SpecialtyName);
