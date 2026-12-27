namespace UniversityManagement.Api.Services.TestData;

/// <summary>
/// The dates of the test data, counted from the day it is loaded: the academic year of that day and the
/// one before. In summer the second semester stays the current one.
/// </summary>
public class TestDataCalendar
{
    private const int WeeksBefore = 4;
    private const int WeeksAfter = 2;

    public TestDataCalendar(DateOnly today)
    {
        Today = today;
        Year = today.Month >= 9 ? today.Year : today.Year - 1;
        CurrentNumber = today >= Start(Year, 2) ? 2 : 1;

        var (start, end) = (Start(Year, CurrentNumber), End(Year, CurrentNumber));
        var middle = today < end ? today : end;
        ScheduleFrom = Later(start, middle.AddDays(-7 * WeeksBefore));
        ScheduleTo = Earlier(end, middle.AddDays(7 * WeeksAfter - 1));
    }

    public DateOnly Today { get; }

    /// <summary>The calendar year in which the current academic year began.</summary>
    public int Year { get; }

    /// <summary>1 or 2: the semester of the academic year that is going on.</summary>
    public int CurrentNumber { get; }

    public DateOnly ScheduleFrom { get; }
    public DateOnly ScheduleTo { get; }

    public static DateOnly Start(int year, int number) =>
        number == 1 ? new DateOnly(year, 9, 1) : new DateOnly(year + 1, 2, 1);

    public static DateOnly End(int year, int number) =>
        number == 1 ? new DateOnly(year + 1, 1, 31) : new DateOnly(year + 1, 6, 30);

    /// <summary>The semester of the curriculum in which the students of this intake are now.</summary>
    public int PlanSemester(int admissionYear) => (Year - admissionYear) * 2 + CurrentNumber;

    /// <summary>The dates of a semester of the curriculum.</summary>
    public (DateOnly Start, DateOnly End) Dates(int admissionYear, int planSemester)
    {
        var year = admissionYear + (planSemester - 1) / 2;
        var number = (planSemester - 1) % 2 + 1;
        return (Start(year, number), End(year, number));
    }

    private static DateOnly Later(DateOnly first, DateOnly second) => first > second ? first : second;
    private static DateOnly Earlier(DateOnly first, DateOnly second) => first < second ? first : second;
}
