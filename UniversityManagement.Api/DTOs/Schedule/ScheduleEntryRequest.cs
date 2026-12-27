namespace UniversityManagement.Api.DTOs.Schedule;

/// <summary>
/// The group, subgroup and lesson type are not sent: they follow from the assignment. Without
/// <c>TeacherId</c> a new pair goes to the assigned teacher and a changed one keeps its teacher;
/// any other teacher replaces the assigned one.
/// </summary>
public record ScheduleEntryRequest(
    int TeachingAssignmentId,
    DateOnly Date,
    byte PairNumber,
    int ClassroomId,
    int? TeacherId = null);
