using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Entities.Grading;

namespace UniversityManagement.Api.Services.Grading;

public static class GradeFilters
{
    /// <summary>Everything but the search, which depends on what the list shows.</summary>
    public static IQueryable<Grade> Matching(this IQueryable<Grade> query, GradeFilter request)
    {
        if (request.StudentId is { } studentId)
        {
            query = query.Where(g => g.StudentId == studentId);
        }

        if (request.GroupId is { } groupId)
        {
            query = query.Where(g => g.Assessment.TeachingAssignment.GroupId == groupId);
        }

        if (request.SubjectId is { } subjectId)
        {
            query = query.Where(g => g.Assessment.TeachingAssignment.CurriculumItem.SubjectId == subjectId);
        }

        return request.SemesterId is { } semesterId
            ? query.Where(g => g.Assessment.TeachingAssignment.SemesterId == semesterId)
            : query;
    }
}
