using university_schedule_api.DTOs.Common;
using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Schedule;

/// <summary>A pair that has been held.</summary>
/// <param name="HasAttendance">Whether anyone is marked; such a pair cannot be removed.</param>
public record LessonDto(
    int Id,
    int ScheduleEntryId,
    DateOnly Date,
    byte PairNumber,
    int SubjectId,
    string SubjectName,
    LoadType LoadType,
    int GroupId,
    string GroupName,
    byte? Subgroup,
    int TeacherId,
    string TeacherName,
    string? Topic,
    bool HasAttendance) : ResourceDto(Id);
