using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Schedule;

/// <summary>
/// One pair of one group on one date. <c>StartTime</c> and <c>EndTime</c> come from the bell schedule,
/// <c>Week</c> is the study week of the semester, <c>LessonId</c> is set once the pair has been held.
/// </summary>
public record ScheduleEntryDto(
    int Id,
    DateOnly Date,
    byte Week,
    byte PairNumber,
    TimeOnly? StartTime,
    TimeOnly? EndTime,
    int TeachingAssignmentId,
    int SemesterId,
    int SubjectId,
    string SubjectName,
    LoadType LoadType,
    int LessonTypeId,
    string LessonTypeName,
    int GroupId,
    string GroupName,
    byte? Subgroup,
    byte? Stream,
    int TeacherId,
    string TeacherName,
    int ClassroomId,
    int ClassroomNumber,
    string? ClassroomName,
    int BuildingId,
    string BuildingName,
    int? LessonId) : ResourceDto(Id)
{
    public DayOfWeek DayOfWeek => Date.DayOfWeek;
}
