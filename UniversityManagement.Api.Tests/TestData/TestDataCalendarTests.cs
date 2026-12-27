using UniversityManagement.Api.Services.TestData;

namespace UniversityManagement.Api.Tests.TestData;

public class TestDataCalendarTests
{
    [Theory]
    [InlineData("2026-11-18", 2026, 1, "2026-10-21", "2026-12-01")]
    [InlineData("2026-09-01", 2026, 1, "2026-09-01", "2026-09-14")]
    [InlineData("2027-01-31", 2026, 1, "2027-01-03", "2027-01-31")]
    [InlineData("2027-02-01", 2026, 2, "2027-02-01", "2027-02-14")]
    [InlineData("2027-08-31", 2026, 2, "2027-06-02", "2027-06-30")]
    public void The_dates_follow_the_day_of_loading(string today, int year, int number, string from, string to)
    {
        var calendar = new TestDataCalendar(DateOnly.Parse(today));

        Assert.Equal((year, number), (calendar.Year, calendar.CurrentNumber));
        Assert.Equal((DateOnly.Parse(from), DateOnly.Parse(to)), (calendar.ScheduleFrom, calendar.ScheduleTo));
    }

    [Fact]
    public void Semesters_of_a_curriculum_are_counted_from_the_admission()
    {
        var calendar = new TestDataCalendar(new DateOnly(2027, 3, 1));

        Assert.Equal(2, calendar.PlanSemester(2026));
        Assert.Equal(4, calendar.PlanSemester(2025));
        Assert.Equal((new DateOnly(2026, 9, 1), new DateOnly(2027, 1, 31)), calendar.Dates(2025, 3));
    }
}
