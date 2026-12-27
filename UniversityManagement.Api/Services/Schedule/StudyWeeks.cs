namespace UniversityManagement.Api.Services.Schedule;

/// <summary>Study weeks of a semester; the first one is the week its start date falls into.</summary>
public static class StudyWeeks
{
    public static DateOnly Monday(DateOnly date) => date.AddDays(-(((int)date.DayOfWeek + 6) % 7));

    public static int Number(DateOnly semesterStart, DateOnly date) =>
        (date.DayNumber - Monday(semesterStart).DayNumber) / 7 + 1;
}
