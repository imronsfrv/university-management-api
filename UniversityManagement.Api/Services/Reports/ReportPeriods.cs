using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Schedule;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Reports;

/// <summary>Turns what the user chose into the first and the last day of a report.</summary>
public class ReportPeriods(ReportSemesters semesters, UniversityCalendar calendar)
{
    public async Task<(DateOnly From, DateOnly To)> OfAsync(
        ReportPeriodQuery query, CancellationToken cancellationToken)
    {
        if (query.Period is { } period)
        {
            return await AroundAsync(period, query.Date ?? calendar.Today, cancellationToken);
        }

        if (query.SemesterId is not null)
        {
            var semester = await semesters.GetAsync(query.SemesterId, cancellationToken);
            return (semester.StartDate, semester.EndDate);
        }

        if (query is not { DateFrom: { } from, DateTo: { } to })
        {
            throw FieldError.For("Period", "Укажите период, семестр или обе даты");
        }

        return from <= to ? (from, to) : throw FieldError.For("DateTo", "Конец периода раньше начала");
    }

    private async Task<(DateOnly From, DateOnly To)> AroundAsync(
        ReportPeriod period, DateOnly date, CancellationToken cancellationToken)
    {
        switch (period)
        {
            case ReportPeriod.Week:
                var monday = StudyWeeks.Monday(date);
                return (monday, monday.AddDays(6));
            case ReportPeriod.Month:
                var first = new DateOnly(date.Year, date.Month, 1);
                return (first, first.AddMonths(1).AddDays(-1));
            case ReportPeriod.Semester:
                var semester = await semesters.AtAsync(date, cancellationToken);
                return (semester.StartDate, semester.EndDate);
            default:
                throw new ArgumentOutOfRangeException(nameof(period), period, null);
        }
    }
}
