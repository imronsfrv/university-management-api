namespace university_schedule_api.DTOs.Schedule;

/// <summary>
/// The group, subgroup and lesson type are not sent: they follow from the assignment. Without
/// <c>TeacherId</c> the assigned teacher gives the pair; another one replaces them.
/// </summary>
public record ScheduleEntryRequest(
    int TeachingAssignmentId,
    DateOnly Date,
    byte PairNumber,
    int ClassroomId,
    int? TeacherId = null);
