using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Entities.Teachers;
using UniversityManagement.Api.Options.Reports;
using UniversityManagement.Api.Services.Curricula;

namespace UniversityManagement.Api.Services.Reports;

/// <summary>The hours teachers have actually given: each held pair, whoever was to give it.</summary>
public class HeldHours(AppDbContext db, IOptions<ReportOptions> options)
{
    /// <returns>Only the teachers who gave anything.</returns>
    public async Task<IReadOnlyDictionary<int, TeachingLoadHours>> OfAsync(
        IQueryable<Teacher> teachers, int yearId, byte? semesterNumber, CancellationToken cancellationToken)
    {
        // A lecture to a stream has a row for each group, but the teacher is in one place at a time.
        var pairs = await db.Lessons
            .Where(l => teachers.Any(t => t.Id == l.TeacherId)
                && l.ScheduleEntry.TeachingAssignment.Semester.AcademicYearId == yearId
                && (semesterNumber == null
                    || l.ScheduleEntry.TeachingAssignment.Semester.Number == semesterNumber))
            .Select(l => new
            {
                l.TeacherId,
                l.ScheduleEntry.TeachingAssignment.LoadType,
                l.ScheduleEntry.Date,
                l.ScheduleEntry.PairNumber
            })
            .Distinct()
            .GroupBy(p => new { p.TeacherId, p.LoadType })
            .Select(g => new { g.Key.TeacherId, g.Key.LoadType, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return pairs
            .GroupBy(p => p.TeacherId)
            .ToDictionary(g => g.Key, g => TeachingLoadCalculator.ByType(type =>
                g.Where(p => p.LoadType == type).Sum(p => p.Count) * options.Value.PairHours));
    }
}
