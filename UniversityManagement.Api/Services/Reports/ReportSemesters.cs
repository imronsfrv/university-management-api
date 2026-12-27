using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Reports;

public class ReportSemesters(AppDbContext db)
{
    public async Task<ReportSemester> GetAsync(int? id, CancellationToken cancellationToken) =>
        id is null
            ? throw FieldError.For("SemesterId", "Укажите семестр")
            : await FindAsync(s => s.Id == id, cancellationToken)
                ?? throw FieldError.For("SemesterId", "Такого семестра нет");

    /// <summary>The semester the day falls into.</summary>
    public async Task<ReportSemester> AtAsync(DateOnly date, CancellationToken cancellationToken) =>
        await FindAsync(s => s.StartDate <= date && s.EndDate >= date, cancellationToken)
        ?? throw FieldError.For("Date", $"На {date:dd.MM.yyyy} нет семестра");

    private Task<ReportSemester?> FindAsync(
        Expression<Func<Semester, bool>> matches, CancellationToken cancellationToken) =>
        db.Semesters
            .Where(matches)
            .OrderBy(s => s.StartDate)
            .Select(s => new ReportSemester(
                s.Id, s.AcademicYear.Name, s.AcademicYear.StartDate.Year, s.Number, s.StartDate, s.EndDate))
            .FirstOrDefaultAsync(cancellationToken);
}
