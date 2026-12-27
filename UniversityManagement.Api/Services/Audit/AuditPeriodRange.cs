using UniversityManagement.Api.DTOs.Audit;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Audit;

/// <summary>Turns the date filters, given in the university's time zone, into UTC moments.</summary>
public static class AuditPeriodRange
{
    /// <summary><c>From</c> is included, <c>Before</c> is not; a missing side is not limited.</summary>
    public static (DateTime? From, DateTime? Before) Of(AuditQuery query, DateTimeOffset now, TimeZoneInfo zone)
    {
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);
        var (first, last) = query.PeriodType is { } period ? Days(period, today) : (query.StartDate, query.EndDate);

        return (
            first is { } from ? StartOfDay(from, zone) : null,
            last is { } to && to < DateOnly.MaxValue ? StartOfDay(to.AddDays(1), zone) : null);
    }

    private static (DateOnly? First, DateOnly? Last) Days(AuditPeriod period, DateOnly today)
    {
        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        var month = new DateOnly(today.Year, today.Month, 1);
        var year = new DateOnly(today.Year, 1, 1);

        return period switch
        {
            AuditPeriod.Today => (today, today),
            AuditPeriod.Yesterday => (today.AddDays(-1), today.AddDays(-1)),
            AuditPeriod.Week => (monday, monday.AddDays(6)),
            AuditPeriod.LastWeek => (monday.AddDays(-7), monday.AddDays(-1)),
            AuditPeriod.Month => (month, month.AddMonths(1).AddDays(-1)),
            AuditPeriod.LastMonth => (month.AddMonths(-1), month.AddDays(-1)),
            AuditPeriod.Year => (year, year.AddYears(1).AddDays(-1)),
            AuditPeriod.LastYear => (year.AddYears(-1), year.AddDays(-1)),
            _ => (null, null)
        };
    }

    private static DateTime StartOfDay(DateOnly day, TimeZoneInfo zone)
    {
        var midnight = day.ToDateTime(TimeOnly.MinValue);
        // Where the clocks jump over midnight, the day starts an hour later.
        if (zone.IsInvalidTime(midnight))
        {
            midnight = midnight.AddHours(1);
        }

        return TimeZoneInfo.ConvertTimeToUtc(midnight, zone);
    }
}
