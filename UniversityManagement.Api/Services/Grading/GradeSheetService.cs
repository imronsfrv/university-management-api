using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Grading;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Grading;

/// <summary>The list of students of one assessment: it is read and graded at once.</summary>
public class GradeSheetService(
    AppDbContext db,
    AssessmentScope scope,
    AssessmentRoster roster,
    AssessmentRules rules,
    GradingLock gradingLock,
    IValidator<GradeSheetRequest> validator,
    ICurrentAccess current,
    UniversityCalendar calendar)
{
    public async Task<GradeSheetDto> GetAsync(int assessmentId, CancellationToken cancellationToken)
    {
        var assessment = await scope.LoadAsync(assessmentId, cancellationToken);
        var subjectId = assessment.TeachingAssignment.CurriculumItem.SubjectId;
        var semester = assessment.TeachingAssignment.CurriculumItem.Semester;
        var isStatement = AssessmentKinds.WithStatement.Contains(assessment.Kind);

        var rows = await roster.Of(assessment)
            .AsNoTracking()
            .OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ThenBy(s => s.MiddleName).ThenBy(s => s.Id)
            .Select(s => new GradeSheetRowDto(
                s.Id,
                (s.LastName + " " + s.FirstName + " " + s.MiddleName).Trim(),
                s.Grades.Where(g => g.AssessmentId == assessmentId).Select(g => g.Score).FirstOrDefault(),
                s.Grades.Where(g => g.AssessmentId == assessmentId).Select(g => g.IsPassed).FirstOrDefault(),
                s.Grades.Any(g => g.AssessmentId == assessmentId && g.IsAbsent),
                s.Grades
                    .Where(g => isStatement
                        && !AssessmentKinds.WithStatement.Contains(g.Assessment.Kind)
                        && g.Assessment.TeachingAssignment.CurriculumItem.SubjectId == subjectId
                        && g.Assessment.TeachingAssignment.CurriculumItem.Semester == semester)
                    .OrderBy(g => g.Assessment.Date).ThenBy(g => g.Id)
                    .Select(g => new SemesterMarkDto(
                        g.AssessmentId, g.Assessment.Kind, g.Assessment.Name, g.Assessment.Date,
                        g.Score, g.IsPassed, g.IsAbsent))
                    .ToList()))
            .ToListAsync(cancellationToken);

        return new GradeSheetDto(assessmentId, await CanEditAsync(assessment, cancellationToken), rows);
    }

    public async Task<GradeSheetDto> SaveAsync(
        int assessmentId, GradeSheetRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        await using (var transaction = await db.Database.BeginTransactionAsync(cancellationToken))
        {
            await gradingLock.AcquireAsync(cancellationToken);
            var assessment = await scope.LoadAsync(assessmentId, cancellationToken);
            EnsureCanGrade(assessment);
            EnsureFitsControlForm(assessment, request.Grades);

            var ids = request.Grades.Select(g => g.StudentId).ToList();
            if (await roster.Of(assessment).CountAsync(s => ids.Contains(s.Id), cancellationToken) < ids.Count)
            {
                throw FieldError.For("Grades", "В списке этого мероприятия есть не все указанные студенты");
            }

            await EnsureRetakesStandAsync(assessment, request.Grades, cancellationToken);

            var teacherId = await TeacherIdAsync(assessment, cancellationToken);
            var existing = await db.Grades
                .Where(g => g.AssessmentId == assessmentId && ids.Contains(g.StudentId))
                .ToDictionaryAsync(g => g.StudentId, cancellationToken);
            foreach (var mark in request.Grades)
            {
                Apply(assessmentId, teacherId, mark, existing.GetValueOrDefault(mark.StudentId));
            }

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        return await GetAsync(assessmentId, cancellationToken);
    }

    private void Apply(int assessmentId, int teacherId, GradeMarkRequest mark, Grade? grade)
    {
        if (IsEmpty(mark))
        {
            if (grade is not null)
            {
                db.Remove(grade);
            }

            return;
        }

        if (grade is null)
        {
            grade = new Grade { AssessmentId = assessmentId, StudentId = mark.StudentId };
            db.Add(grade);
        }
        else if (grade.Score == mark.Score && grade.IsPassed == mark.IsPassed && grade.IsAbsent == mark.IsAbsent)
        {
            // Sent again as it was: it stays with whoever gave it.
            return;
        }

        grade.Score = mark.Score;
        grade.IsPassed = mark.IsPassed;
        grade.IsAbsent = mark.IsAbsent;
        grade.TeacherId = teacherId;
        grade.GradedOn = calendar.Today;
    }

    private void EnsureCanGrade(Assessment assessment)
    {
        if (assessment.ClosedAt is not null)
        {
            throw AppException.Conflict(ErrorKeys.StatementClosed);
        }

        if (assessment.Date > calendar.Today)
        {
            throw AppException.Conflict(ErrorKeys.AssessmentAhead);
        }
    }

    private static void EnsureFitsControlForm(Assessment assessment, IReadOnlyList<GradeMarkRequest> marks)
    {
        if (assessment.ControlForm.IsPassFail && marks.Any(m => m.Score is not null))
        {
            throw FieldError.For("Grades", "По этой форме контроля ставят «зачтено» или «не зачтено», а не балл");
        }

        if (!assessment.ControlForm.IsPassFail && marks.Any(m => m.IsPassed is not null))
        {
            throw FieldError.For("Grades", "По этой форме контроля ставят балл от 2 до 5");
        }
    }

    /// <summary>
    /// Once a student has a result of a retake, the earlier attempt has to stay failed, or there would
    /// have been nothing to retake.
    /// </summary>
    private async Task EnsureRetakesStandAsync(
        Assessment assessment, IReadOnlyList<GradeMarkRequest> marks, CancellationToken cancellationToken)
    {
        var ids = marks.Where(m => IsEmpty(m) || m.IsPassed == true || m.Score >= 3)
            .Select(m => m.StudentId)
            .ToList();
        if (ids.Count == 0 || !AssessmentKinds.WithStatement.Contains(assessment.Kind))
        {
            return;
        }

        var attempt = assessment.Attempt;
        if (await rules.Attempts(assessment.Kind, assessment.TeachingAssignment)
            .AnyAsync(a => a.Attempt > attempt && a.Grades.Any(g => ids.Contains(g.StudentId)), cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.GradeHasRetake);
        }
    }

    /// <summary>Whoever gives the result; an administrator does it for the teacher of the assignment.</summary>
    private async Task<int> TeacherIdAsync(Assessment assessment, CancellationToken cancellationToken)
    {
        var userId = current.User!.UserId;
        return await db.Users.Where(u => u.Id == userId).Select(u => u.TeacherId).FirstOrDefaultAsync(cancellationToken)
            ?? assessment.TeachingAssignment.TeacherId;
    }

    private async Task<bool> CanEditAsync(Assessment assessment, CancellationToken cancellationToken) =>
        assessment.ClosedAt is null
        && assessment.Date <= calendar.Today
        && current.User?.Find(PermissionNames.GradesManage) is { } access
        && await scope.Limit(db.Assessments, access).AnyAsync(a => a.Id == assessment.Id, cancellationToken);

    private static bool IsEmpty(GradeMarkRequest mark) => mark is { Score: null, IsPassed: null, IsAbsent: false };
}
