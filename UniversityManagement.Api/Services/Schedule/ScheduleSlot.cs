namespace UniversityManagement.Api.Services.Schedule;

/// <summary>Where and when a pair is, and who gives it.</summary>
public record ScheduleSlot(DateOnly Date, byte PairNumber, int ClassroomId, int TeacherId);
