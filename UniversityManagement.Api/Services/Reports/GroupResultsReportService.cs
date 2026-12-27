using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Grading;

namespace UniversityManagement.Api.Services.Reports;

/// <summary>
/// The last attempts of each group in one semester. A teacher sees only the subjects they teach, as
/// everywhere in the grades.
/// </summary>
public class GroupResultsReportService(
    AppDbContext db, CourseResults results, AssessmentScope scope, ICurrentAccess current, ReportSemesters semesters)
{
    public async Task<GroupResultsDto> GetAsync(GroupResultsQuery query, CancellationToken cancellationToken)
    {
        var semester = await semesters.GetAsync(query.SemesterId, cancellationToken);
        var facultyId = query.FacultyId;
        var grades = scope.Limit(results.Latest, current.Granted!, wholeGroups: true)
            .Where(g => g.Assessment.TeachingAssignment.SemesterId == semester.Id
                && (facultyId == null
                    || g.Assessment.TeachingAssignment.Group.Specialty.Department.FacultyId == facultyId));

        var counts = (await grades
                .GroupBy(g => new
                {
                    g.Assessment.TeachingAssignment.GroupId, g.Score, g.IsPassed, g.IsAbsent
                })
                .Select(g => new { g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken))
            .ToLookup(g => g.Key.GroupId, g => new ResultCount(g.Key.Score, g.Key.IsPassed, g.Key.IsAbsent, g.Count));

        var groups = await db.Groups
            .Where(g => grades.Any(x => x.Assessment.TeachingAssignment.GroupId == g.Id))
            .OrderBy(g => g.Specialty.Department.Faculty.Name).ThenBy(g => g.Name).ThenBy(g => g.Id)
            .Select(g => new
            {
                g.Id,
                g.Name,
                Faculty = g.Specialty.Department.Faculty.Name,
                Specialty = g.Specialty.Name,
                g.AdmissionYear
            })
            .ToListAsync(cancellationToken);

        // Without an admission year a group has no curriculum, and so no results.
        var rows = groups
            .Select(g => new GroupResultsRowDto(
                g.Id, g.Name, g.Faculty, g.Specialty, semester.CourseOf(g.AdmissionYear!.Value),
                GradeTotals.Of(counts[g.Id])))
            .Where(g => query.Course is null || g.Course == query.Course)
            .ToList();

        return new GroupResultsDto(
            semester.YearName, semester.Number, rows, GradeTotals.Of(rows.SelectMany(r => counts[r.GroupId])));
    }
}
