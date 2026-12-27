namespace UniversityManagement.Api.Services.TestData.Model;

/// <summary>
/// What takes one slot every week: a class of a group, a lecture of several groups, or both subgroups
/// at once.
/// </summary>
/// <param name="Assignments">What to put into the schedule; the API adds the other groups of a stream itself.</param>
public record WeeklyClass(
    IReadOnlyList<TestAssignment> Assignments, IReadOnlyList<int> GroupIds, TestClassroomKind Kind);
