using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Options.Reports;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Services.Reports;

/// <summary>
/// The share of the time classrooms are used. They belong to no faculty, so a dean sees them all, as in
/// the schedule. The database knows no holidays, so they count as working days.
/// </summary>
public class ClassroomLoadReportService(
    AppDbContext db, ICurrentAccess current, ReportPeriods periods, IOptions<ReportOptions> options)
{
    public async Task<ClassroomLoadDto> GetAsync(ClassroomLoadQuery query, CancellationToken cancellationToken)
    {
        current.EnsureNotOnlyOwn();
        var (from, to) = await periods.OfAsync(query, cancellationToken);
        var available = WorkingDays(from, to, options.Value.WorkingDays) * options.Value.PairsPerDay;

        var used = await db.ScheduleEntries
            .Where(e => e.Date >= from && e.Date <= to)
            .Select(e => new { e.ClassroomId, e.Date, e.PairNumber })
            .Distinct()
            .GroupBy(e => e.ClassroomId)
            .Select(g => new { ClassroomId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.ClassroomId, g => g.Count, cancellationToken);

        var buildingId = query.BuildingId;
        var typeId = query.ClassroomTypeId;
        var classrooms = await db.Classrooms
            .Where(c => (buildingId == null || c.BuildingId == buildingId)
                && (typeId == null || c.ClassroomTypeId == typeId))
            .OrderBy(c => c.Building.Name).ThenBy(c => c.Number).ThenBy(c => c.Id)
            .Select(c => new
            {
                c.Id, c.Number, c.Name, Building = c.Building.Name, Type = c.ClassroomType.Name, c.Capacity
            })
            .ToListAsync(cancellationToken);

        var rows = classrooms
            .Select(c =>
            {
                var count = used.GetValueOrDefault(c.Id);
                return new ClassroomLoadRowDto(
                    c.Id, c.Number, c.Name, c.Building, c.Type, c.Capacity, count,
                    ReportMath.Percent(count, available));
            })
            .ToList();
        var total = rows.Sum(r => r.UsedPairs);

        return new ClassroomLoadDto(
            from, to, available, rows, total, ReportMath.Percent(total, (long)available * rows.Count));
    }

    /// <summary>The first days of each week, counted from Monday.</summary>
    public static int WorkingDays(DateOnly from, DateOnly to, int perWeek)
    {
        var days = to.DayNumber - from.DayNumber + 1;
        var rest = Enumerable.Range(0, days % 7).Count(i => ((int)from.AddDays(i).DayOfWeek + 6) % 7 < perWeek);
        return days / 7 * perWeek + rest;
    }
}
