using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Options.Reports;
using UniversityManagement.Api.Services.Curricula;
using UniversityManagement.Api.Services.Teachers;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Reports;

/// <summary>The planned and the held hours of each teacher the permission covers.</summary>
public class TeachingLoadReportService(
    AppDbContext db, TeacherScope scope, PlannedHours planned, HeldHours held, IOptions<ReportOptions> options)
{
    private static readonly TeachingLoadHours None = TeachingLoadCalculator.ByType(_ => 0);

    public async Task<TeachingLoadReportDto> GetAsync(
        TeachingLoadReportQuery query, CancellationToken cancellationToken)
    {
        if (query.SemesterNumber is < 1 or > 2)
        {
            throw FieldError.For("SemesterNumber", "Номер семестра: 1 или 2");
        }

        var yearId = query.AcademicYearId ?? throw FieldError.For("AcademicYearId", "Укажите учебный год");
        var year = await db.AcademicYears
            .Where(y => y.Id == yearId)
            .Select(y => y.Name)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw FieldError.For("AcademicYearId", "Такого учебного года нет");

        var teachers = scope.Granted.Matching(query.FacultyId, query.DepartmentId, query.TeacherId);
        var plannedHours = await planned.OfAsync(teachers, yearId, query.SemesterNumber, cancellationToken);
        var heldHours = await held.OfAsync(teachers, yearId, query.SemesterNumber, cancellationToken);
        var people = await teachers
            .OrderBy(t => t.LastName).ThenBy(t => t.FirstName).ThenBy(t => t.MiddleName).ThenBy(t => t.Id)
            .Select(t => new
            {
                t.Id,
                Name = (t.LastName + " " + t.FirstName + " " + t.MiddleName).Trim(),
                Department = t.Department.Name,
                Position = t.Position.Name,
                t.Rate
            })
            .ToListAsync(cancellationToken);

        var rows = people
            .Select(t =>
            {
                var plan = plannedHours.GetValueOrDefault(t.Id, None);
                var fact = heldHours.GetValueOrDefault(t.Id, None);
                return new TeachingLoadReportRowDto(
                    t.Id, t.Name, t.Department, t.Position, t.Rate, plan, fact,
                    ReportMath.Percent(fact.Total, plan.Total));
            })
            .ToList();
        var totalPlanned = rows.Aggregate(None, (sum, row) => sum + row.Planned);
        var totalHeld = rows.Aggregate(None, (sum, row) => sum + row.Held);

        return new TeachingLoadReportDto(
            year,
            query.SemesterNumber,
            options.Value.PairHours,
            rows,
            totalPlanned,
            totalHeld,
            ReportMath.Percent(totalHeld.Total, totalPlanned.Total));
    }
}
