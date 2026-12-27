using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Curricula;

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
