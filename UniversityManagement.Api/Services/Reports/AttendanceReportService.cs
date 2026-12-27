using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Services.Attendances;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Reports;

/// <summary>
/// The attendance of a period, by the same rules as the statistics: a teacher sees the pairs they gave.
/// </summary>
public class AttendanceReportService(
    AppDbContext db, AttendanceStatisticsService statistics, ReportPeriods periods)
{
    public async Task<AttendanceReportDto> ByStudentAsync(
        AttendanceReportQuery query, CancellationToken cancellationToken)
    {
        if (query.GroupId is null)
        {
            throw FieldError.For("GroupId", "Укажите группу");
        }

        var filter = await FilterAsync(query, cancellationToken);
        return await ReportAsync(
            filter, await statistics.AllStudentsAsync(filter, cancellationToken), cancellationToken);
    }

    public async Task<AttendanceReportDto> ByGroupAsync(
        AttendanceReportQuery query, CancellationToken cancellationToken)
    {
        var filter = await FilterAsync(query, cancellationToken);
        return await ReportAsync(
            filter, await statistics.AllGroupsAsync(filter, cancellationToken), cancellationToken);
    }

    private async Task<AttendanceFilter> FilterAsync(
        AttendanceReportQuery query, CancellationToken cancellationToken)
    {
        var (from, to) = await periods.OfAsync(query, cancellationToken);
        return new AttendanceFilter
        {
            GroupId = query.GroupId,
            FacultyId = query.FacultyId,
            SubjectId = query.SubjectId,
            DateFrom = from,
            DateTo = to
        };
    }

    private async Task<AttendanceReportDto> ReportAsync(
        AttendanceFilter filter, IReadOnlyList<AttendanceStatisticsDto> rows, CancellationToken cancellationToken)
    {
        var group = await db.Groups
            .Where(g => g.Id == filter.GroupId)
            .Select(g => g.Name)
            .FirstOrDefaultAsync(cancellationToken);
        var subject = await db.Subjects
            .Where(s => s.Id == filter.SubjectId)
            .Select(s => s.Name)
            .FirstOrDefaultAsync(cancellationToken);

        return new AttendanceReportDto(
            filter.DateFrom!.Value,
            filter.DateTo!.Value,
            group,
            subject,
            rows,
            new AttendanceTotalsDto(
                rows.Sum(r => r.Present), rows.Sum(r => r.Late), rows.Sum(r => r.Absent), rows.Sum(r => r.Excused)));
    }
}
