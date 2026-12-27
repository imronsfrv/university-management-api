using UniversityManagement.Api.DTOs.Audit;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Audit;

namespace UniversityManagement.Api.Tests.Audit;

public class AuditPeriodRangeTests
{
    // Sunday evening in UTC is already Monday, the 1st of March, five hours to the east.
    private static readonly DateTimeOffset Now = new(2026, 2, 28, 20, 0, 0, TimeSpan.Zero);

    private static readonly TimeZoneInfo East = TimeZoneInfo.CreateCustomTimeZone("east", TimeSpan.FromHours(5), "east", "east");

    [Theory]
    [InlineData(AuditPeriod.Today, "2026-03-01", "2026-03-01")]
    [InlineData(AuditPeriod.Yesterday, "2026-02-28", "2026-02-28")]
    [InlineData(AuditPeriod.Week, "2026-02-23", "2026-03-01")]
    [InlineData(AuditPeriod.LastWeek, "2026-02-16", "2026-02-22")]
    [InlineData(AuditPeriod.Month, "2026-03-01", "2026-03-31")]
    [InlineData(AuditPeriod.LastMonth, "2026-02-01", "2026-02-28")]
    [InlineData(AuditPeriod.Year, "2026-01-01", "2026-12-31")]
    [InlineData(AuditPeriod.LastYear, "2025-01-01", "2025-12-31")]
    public void Periods_are_calendar_days_of_the_time_zone(AuditPeriod period, string first, string last)
    {
        // The dates are ignored when a period is given.
        var query = new AuditQuery { PeriodType = period, StartDate = new DateOnly(2000, 1, 1) };

        var (from, before) = AuditPeriodRange.Of(query, Now, East);

        Assert.Equal(Midnight(first), from);
        Assert.Equal(Midnight(last).AddDays(1), before);
    }

    [Fact]
    public void Both_dates_are_included_and_each_is_optional()
    {
        var day = new DateOnly(2026, 2, 10);

        var one = AuditPeriodRange.Of(new AuditQuery { StartDate = day, EndDate = day }, Now, East);
        var open = AuditPeriodRange.Of(new AuditQuery { StartDate = day }, Now, East);

        Assert.Equal((Midnight("2026-02-10"), Midnight("2026-02-11")), (one.From!.Value, one.Before!.Value));
        Assert.Null(open.Before);
    }

    private static DateTime Midnight(string day) =>
        DateOnly.Parse(day).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc).AddHours(-5);
}
