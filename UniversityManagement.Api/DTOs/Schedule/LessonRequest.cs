namespace UniversityManagement.Api.DTOs.Schedule;

/// <summary>The teacher is not sent: it is the one the schedule names for the pair.</summary>
public record LessonRequest(int ScheduleEntryId, string? Topic = null);
