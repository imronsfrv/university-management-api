using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Entities.Grading;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Grading;

/// <summary>
/// What an assessment has to agree with: the curriculum, the semester and the other statements of the
/// course. It also sets the control form and the name when the request leaves them out.
/// </summary>
public class AssessmentRules(AppDbContext db)
{
    public async Task ApplyAsync(Assessment assessment, CancellationToken cancellationToken)
    {
        var assignment = await db.TeachingAssignments.AsNoTracking()
            .Include(a => a.CurriculumItem)
            .Include(a => a.Semester)
            .FirstOrDefaultAsync(a => a.Id == assessment.TeachingAssignmentId, cancellationToken)
            ?? throw AppException.BadRequest(ErrorKeys.RelatedNotFound);

        ApplyControlForm(assessment, assignment.CurriculumItem);
        if (assessment.Name.Length == 0)
        {
            assessment.Name = await db.ControlForms
                .Where(f => f.Id == assessment.ControlFormId)
                .Select(f => f.Name)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw AppException.BadRequest(ErrorKeys.RelatedNotFound);
        }

        await EnsureDateAsync(assessment, assignment, cancellationToken);
        await EnsureOnlyStatementAsync(assessment, assignment, cancellationToken);
    }

    /// <summary>The attempts of one course in one group, this one included.</summary>
    public IQueryable<Assessment> Attempts(AssessmentKind kind, TeachingAssignment assignment)
    {
        var itemId = assignment.CurriculumItemId;
        var groupId = assignment.GroupId;
        return db.Assessments.Where(a => a.Kind == kind
            && a.TeachingAssignment.CurriculumItemId == itemId
            && a.TeachingAssignment.GroupId == groupId);
    }

    private static void ApplyControlForm(Assessment assessment, CurriculumItem item)
    {
        switch (assessment.Kind)
        {
            case AssessmentKind.Final when assessment.ControlFormId == 0:
                assessment.ControlFormId = item.ControlFormId;
                break;
            case AssessmentKind.Final when assessment.ControlFormId != item.ControlFormId:
                throw FieldError.For("ControlFormId", "В учебном плане у этого предмета другая форма контроля");
            case AssessmentKind.Coursework when !item.HasCoursework:
                throw FieldError.For("Kind", "В учебном плане у этого предмета нет курсовой");
        }
    }

    /// <summary>Exams and retakes may take place after the semester, the rest only during it.</summary>
    private async Task EnsureDateAsync(
        Assessment assessment, TeachingAssignment assignment, CancellationToken cancellationToken)
    {
        var semester = assignment.Semester;
        if (assessment.Date < semester.StartDate)
        {
            throw FieldError.For("Date", $"Семестр начинается {semester.StartDate:dd.MM.yyyy}");
        }

        if (!AssessmentKinds.WithStatement.Contains(assessment.Kind))
        {
            if (assessment.Date > semester.EndDate)
            {
                throw FieldError.For("Date", $"Семестр заканчивается {semester.EndDate:dd.MM.yyyy}");
            }

            return;
        }

        var attempt = assessment.Attempt;
        var previous = await Attempts(assessment.Kind, assignment)
            .Where(a => a.Attempt < attempt)
            .MaxAsync(a => (DateOnly?)a.Date, cancellationToken);
        if (assessment.Date < previous)
        {
            throw FieldError.For("Date", $"Прошлая сдача была {previous:dd.MM.yyyy}, пересдача не может быть раньше");
        }
    }

    private async Task EnsureOnlyStatementAsync(
        Assessment assessment, TeachingAssignment assignment, CancellationToken cancellationToken)
    {
        var id = assessment.Id;
        var attempt = assessment.Attempt;
        if (AssessmentKinds.WithStatement.Contains(assessment.Kind)
            && await Attempts(assessment.Kind, assignment)
                .AnyAsync(a => a.Id != id && a.Attempt == attempt, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.StatementExists);
        }
    }
}
