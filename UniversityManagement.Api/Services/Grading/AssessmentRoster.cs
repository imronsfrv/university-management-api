using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Grading;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Services.Students;

namespace UniversityManagement.Api.Services.Grading;

/// <summary>
/// Who is on the list of an assessment. Everyday marks and modules: those who attend the classes. A
/// statement: those of the group who have not passed the course yet. A closed one keeps its list.
/// </summary>
public class AssessmentRoster(AppDbContext db, ClassRoster classes, CourseResults results)
{
    /// <param name="assessment">With its teaching assignment and curriculum item.</param>
    public IQueryable<Student> Of(Assessment assessment)
    {
        var id = assessment.Id;
        var graded = db.Students.Where(s => s.Grades.Any(g => g.AssessmentId == id));
        if (assessment.ClosedAt is not null)
        {
            return graded;
        }

        var expected = AssessmentKinds.WithStatement.Contains(assessment.Kind)
            ? NotPassed(assessment)
            : classes.Classes(
                assessment.TeachingAssignmentId, assessment.TeachingAssignment.GroupId, assessment.Date);
        return db.Students.Where(s => expected.Any(x => x.Id == s.Id) || graded.Any(x => x.Id == s.Id));
    }

    private IQueryable<Student> NotPassed(Assessment assessment)
    {
        var id = assessment.Id;
        var kind = assessment.Kind;
        var subjectId = assessment.TeachingAssignment.CurriculumItem.SubjectId;
        var semester = assessment.TeachingAssignment.CurriculumItem.Semester;
        var passed = results.Passed.Where(g => g.AssessmentId != id
            && g.Assessment.Kind == kind
            && g.Assessment.TeachingAssignment.CurriculumItem.SubjectId == subjectId
            && g.Assessment.TeachingAssignment.CurriculumItem.Semester == semester);
        return classes.Group(assessment.TeachingAssignment.GroupId, assessment.Date)
            .Where(s => !passed.Any(g => g.StudentId == s.Id));
    }
}
