using System.Linq.Expressions;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Entities.Grading;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Services.Grading;

/// <summary>
/// The average mark and the share of passes by student, group and subject, counted by the database
/// over the last attempts the permission covers and the filters leave.
/// </summary>
public class GradeStatisticsService(CourseResults results, AssessmentScope scope, ICurrentAccess current)
{
    public Task<PagedResult<GradeStatisticsDto>> ByStudentAsync(
        GradeFilter request, CancellationToken cancellationToken) =>
        PageAsync(
            Results(request).Select(g => new Result
            {
                Id = g.StudentId,
                Name = (g.Student.LastName + " " + g.Student.FirstName + " " + g.Student.MiddleName).Trim(),
                Score = g.Score,
                IsPassed = g.IsPassed,
                IsAbsent = g.IsAbsent
            }),
            request,
            cancellationToken);

    public Task<PagedResult<GradeStatisticsDto>> ByGroupAsync(
        GradeFilter request, CancellationToken cancellationToken) =>
        PageAsync(
            Results(request, wholeGroups: true).Select(g => new Result
            {
                Id = g.Assessment.TeachingAssignment.GroupId,
                Name = g.Assessment.TeachingAssignment.Group.Name,
                Score = g.Score,
                IsPassed = g.IsPassed,
                IsAbsent = g.IsAbsent
            }),
            request,
            cancellationToken);

    public Task<PagedResult<GradeStatisticsDto>> BySubjectAsync(
        GradeFilter request, CancellationToken cancellationToken) =>
        PageAsync(
            Results(request).Select(g => new Result
            {
                Id = g.Assessment.TeachingAssignment.CurriculumItem.SubjectId,
                Name = g.Assessment.TeachingAssignment.CurriculumItem.Subject.Name,
                Score = g.Score,
                IsPassed = g.IsPassed,
                IsAbsent = g.IsAbsent
            }),
            request,
            cancellationToken);

    private IQueryable<Grade> Results(GradeFilter request, bool wholeGroups = false) =>
        scope.Limit(results.Latest, current.Granted!, wholeGroups).Matching(request);

    /// <summary>The search and the sorting go by what a row shows.</summary>
    private static Task<PagedResult<GradeStatisticsDto>> PageAsync(
        IQueryable<Result> results, GradeFilter request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            results = results.Where(r => r.Name.Contains(search));
        }

        var rows = results
            .GroupBy(r => new { r.Id, r.Name })
            .Select(g => new Totals
            {
                Id = g.Key.Id,
                Name = g.Key.Name,
                Excellent = g.Count(r => r.Score == 5),
                Good = g.Count(r => r.Score == 4),
                Satisfactory = g.Count(r => r.Score == 3),
                Unsatisfactory = g.Count(r => r.Score == 2),
                Passed = g.Count(r => r.IsPassed == true),
                NotPassed = g.Count(r => r.IsPassed == false),
                Absent = g.Count(r => r.IsAbsent)
            });

        return Sort(rows, request).ToPagedResultAsync(
            request,
            r => new GradeStatisticsDto(r.Id, r.Name, new GradeTotalsDto(
                r.Excellent, r.Good, r.Satisfactory, r.Unsatisfactory, r.Passed, r.NotPassed, r.Absent)),
            cancellationToken);
    }

    private static IOrderedQueryable<Totals> Sort(IQueryable<Totals> rows, PageRequest request)
    {
        // The same figures as in GradeTotalsDto; rows without marks count as 0.
        Expression<Func<Totals, double>> average = r =>
            r.Excellent + r.Good + r.Satisfactory + r.Unsatisfactory == 0
                ? 0
                : (r.Excellent * 5 + r.Good * 4 + r.Satisfactory * 3 + r.Unsatisfactory * 2) * 1.0
                    / (r.Excellent + r.Good + r.Satisfactory + r.Unsatisfactory);
        Expression<Func<Totals, double>> success = r =>
            (r.Excellent + r.Good + r.Satisfactory + r.Passed) * 100.0
                / (r.Excellent + r.Good + r.Satisfactory + r.Unsatisfactory + r.Passed + r.NotPassed + r.Absent);
        Expression<Func<Totals, double>> quality = r =>
            r.Excellent + r.Good + r.Satisfactory + r.Unsatisfactory == 0
                ? 0
                : (r.Excellent + r.Good) * 100.0 / (r.Excellent + r.Good + r.Satisfactory + r.Unsatisfactory);

        var ordered = request.SortBy?.ToLowerInvariant() switch
        {
            null or "" or "name" => By(r => r.Name),
            "average" => By(average),
            "successpercent" => By(success),
            "qualitypercent" => By(quality),
            _ => throw AppException.BadRequest(ErrorKeys.InvalidSort)
        };

        // The id breaks ties, so that pages stay stable.
        return ordered.ThenBy(r => r.Id);

        IOrderedQueryable<Totals> By<TKey>(Expression<Func<Totals, TKey>> field) =>
            request.Descending ? rows.OrderByDescending(field) : rows.OrderBy(field);
    }

    private sealed class Result
    {
        public int Id { get; init; }
        public string Name { get; init; } = null!;
        public byte? Score { get; init; }
        public bool? IsPassed { get; init; }
        public bool IsAbsent { get; init; }
    }

    private sealed class Totals
    {
        public int Id { get; init; }
        public string Name { get; init; } = null!;
        public int Excellent { get; init; }
        public int Good { get; init; }
        public int Satisfactory { get; init; }
        public int Unsatisfactory { get; init; }
        public int Passed { get; init; }
        public int NotPassed { get; init; }
        public int Absent { get; init; }
    }
}
