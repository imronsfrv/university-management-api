using university_schedule_api.DTOs.Common;
using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Curricula;

/// <summary><c>Hours</c> are those of this kind in the curriculum.</summary>
public record TeachingAssignmentDto(
    int Id,
    int CurriculumItemId,
    int CurriculumId,
    int SubjectId,
    string SubjectName,
    int GroupId,
    string GroupName,
    int TeacherId,
    string TeacherName,
    LoadType LoadType,
    byte? Subgroup,
    byte? Stream,
    byte PlanSemester,
    int SemesterId,
    int AcademicYearId,
    string AcademicYearName,
    byte SemesterNumber,
    short Hours) : ResourceDto(Id);
