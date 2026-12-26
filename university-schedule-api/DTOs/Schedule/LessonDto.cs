using university_schedule_api.DTOs.Common;
using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Schedule;

/// <summary>A pair that has been held.</summary>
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
    string? Topic) : ResourceDto(Id);
