using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Grading;

namespace UniversityManagement.Api.Services.Grading;

/// <summary>
/// The final results of students. A course is a subject in one semester of the curriculum, so a result
/// still counts after a transfer to another group.
/// </summary>
public class CourseResults(AppDbContext db)
{
    public IQueryable<Grade> Passed => db.Grades.Where(g =>
        AssessmentKinds.WithStatement.Contains(g.Assessment.Kind) && (g.IsPassed == true || g.Score >= 3));

    /// <summary>One result for each course of a student: that of the last attempt.</summary>
    public IQueryable<Grade> Latest
    {
        get
        {
            var grades = db.Grades;
            return grades.Where(g => AssessmentKinds.WithStatement.Contains(g.Assessment.Kind)
                && !grades.Any(later => later.StudentId == g.StudentId
                    && later.Assessment.Kind == g.Assessment.Kind
                    && later.Assessment.TeachingAssignment.CurriculumItem.SubjectId
                        == g.Assessment.TeachingAssignment.CurriculumItem.SubjectId
                    && later.Assessment.TeachingAssignment.CurriculumItem.Semester
                        == g.Assessment.TeachingAssignment.CurriculumItem.Semester
                    && (later.Assessment.Date > g.Assessment.Date
                        || later.Assessment.Date == g.Assessment.Date
                            && (later.Assessment.Attempt > g.Assessment.Attempt
                                || later.Assessment.Attempt == g.Assessment.Attempt && later.Id > g.Id))));
        }
    }
}
