using UniversityManagement.Api.Services.Reports;

namespace UniversityManagement.Api.Tests.Reports;

public class WorkingDaysTests
{
    [Theory]
    [InlineData("2026-09-14", "2026-09-20", 6, 6)]
    [InlineData("2026-09-14", "2026-09-20", 5, 5)]
    [InlineData("2026-09-20", "2026-09-20", 6, 0)]
    [InlineData("2026-09-19", "2026-09-28", 6, 8)]
    [InlineData("2026-09-01", "2026-09-30", 6, 26)]
    public void Only_the_first_days_of_a_week_count(string from, string to, int perWeek, int expected) =>
        Assert.Equal(expected,
            ClassroomLoadReportService.WorkingDays(DateOnly.Parse(from), DateOnly.Parse(to), perWeek));
}
