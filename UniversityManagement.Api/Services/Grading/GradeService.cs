using System.Linq.Expressions;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Grading;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Grading;

/// <summary>The results one by one, such as those of a student. They are given by assessment.</summary>
public class GradeService(AppDbContext db, AssessmentScope scope, ICurrentAccess current)
    : ReadService<Grade, GradeDto, GradeQuery>(db)
{
    protected override Expression<Func<Grade, GradeDto>> Projection => g => new GradeDto(
        g.Id,
        g.AssessmentId,
        g.Assessment.Kind,
        g.Assessment.Name,
        g.Assessment.Date,
        g.Assessment.Attempt,
        g.Assessment.TeachingAssignment.CurriculumItem.SubjectId,
        g.Assessment.TeachingAssignment.CurriculumItem.Subject.Name,
        g.Assessment.TeachingAssignment.SemesterId,
        g.Assessment.TeachingAssignment.GroupId,
        g.Assessment.TeachingAssignment.Group.Name,
        g.StudentId,
        (g.Student.LastName + " " + g.Student.FirstName + " " + g.Student.MiddleName).Trim(),
        g.Score,
        g.IsPassed,
        g.IsAbsent,
        g.TeacherId,
        (g.Teacher.LastName + " " + g.Teacher.FirstName + " " + g.Teacher.MiddleName).Trim(),
        g.GradedOn);

    protected override SortMap<Grade> Sorting { get; } =
        new SortMap<Grade>(defaultSort: "date", defaultDescending: true)
            .Add("date", g => g.Assessment.Date)
            .Add("studentName", g => g.Student.LastName + " " + g.Student.FirstName)
            .Add("subjectName", g => g.Assessment.TeachingAssignment.CurriculumItem.Subject.Name);

    protected override IQueryable<Grade> Scope(IQueryable<Grade> query) => scope.Limit(query, current.Granted!);

    protected override IQueryable<Grade> Filter(IQueryable<Grade> query, GradeQuery request)
    {
        query = query.Matching(request);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(g =>
                (g.Student.LastName + " " + g.Student.FirstName + " " + g.Student.MiddleName).Contains(search)
                || g.Assessment.TeachingAssignment.CurriculumItem.Subject.Name.Contains(search));
        }

        if (request.AssessmentId is { } assessmentId)
        {
            query = query.Where(g => g.AssessmentId == assessmentId);
        }

        if (request.Kind is { } kind)
        {
            query = query.Where(g => g.Assessment.Kind == kind);
        }

        if (request.DateFrom is { } from)
        {
            query = query.Where(g => g.Assessment.Date >= from);
        }

        return request.DateTo is { } to ? query.Where(g => g.Assessment.Date <= to) : query;
    }
}
