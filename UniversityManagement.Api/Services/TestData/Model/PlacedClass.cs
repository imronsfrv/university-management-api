namespace UniversityManagement.Api.Services.TestData.Model;

/// <param name="ClassroomIds">One for each assignment of the class.</param>
public record PlacedClass(WeeklyClass Class, DayOfWeek Day, byte Pair, IReadOnlyList<int> ClassroomIds);
