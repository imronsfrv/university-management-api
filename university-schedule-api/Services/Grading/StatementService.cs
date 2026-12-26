using FluentValidation;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.DTOs.Grading;
using university_schedule_api.Data;
using university_schedule_api.Entities.Grading;
using university_schedule_api.Enums;
using university_schedule_api.Errors;
using university_schedule_api.Exceptions;

namespace university_schedule_api.Services.Grading;

/// <summary>
/// The statement of an exam, a credit or a coursework: closing it, opening it again and letting those
/// who have not passed take a retake.
/// </summary>
public class StatementService(
    AppDbContext db,
    AssessmentScope scope,
    AssessmentRoster roster,
    AssessmentRules rules,
    GradingLock gradingLock,
    IValidator<RetakeRequest> validator,
    TimeProvider time)
{
    // More names would not fit a message.
    private const int NamesShown = 10;

    public async Task CloseAsync(int id, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await gradingLock.AcquireAsync(cancellationToken);
        var statement = await LoadAsync(id, cancellationToken);
        if (statement.ClosedAt is not null)
        {
            throw AppException.Conflict(ErrorKeys.StatementClosed);
        }

        await EnsureCompleteAsync(statement, cancellationToken);
        statement.ClosedAt = time.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task ReopenAsync(int id, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await gradingLock.AcquireAsync(cancellationToken);
        var statement = await LoadAsync(id, cancellationToken);
        if (statement.ClosedAt is null)
        {
            throw AppException.Conflict(ErrorKeys.StatementNotClosed);
        }

        statement.ClosedAt = null;
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    /// <returns>The id of the new assessment.</returns>
    public async Task<int> RetakeAsync(int id, RetakeRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await gradingLock.AcquireAsync(cancellationToken);
        var statement = await LoadAsync(id, cancellationToken);
        if (statement.ClosedAt is null)
        {
            throw AppException.Conflict(ErrorKeys.StatementNotClosed);
        }

        if (statement.Attempt >= AssessmentKinds.MaxAttempts)
        {
            throw AppException.Conflict(ErrorKeys.NoAttemptsLeft);
        }

        var attempt = statement.Attempt;
        if (await rules.Attempts(statement.Kind, statement.TeachingAssignment)
            .AnyAsync(a => a.Attempt > attempt, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.RetakeExists);
        }

        var retake = new Assessment
        {
            TeachingAssignmentId = statement.TeachingAssignmentId,
            TeachingAssignment = statement.TeachingAssignment,
            ControlFormId = statement.ControlFormId,
            Kind = statement.Kind,
            Name = statement.Name,
            Date = request.Date,
            Attempt = (byte)(attempt + 1)
        };
        await rules.ApplyAsync(retake, cancellationToken);
        if (!await roster.Of(retake).AnyAsync(cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.NobodyToRetake);
        }

        db.Add(retake);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return retake.Id;
    }

    /// <summary>Everything the printed statement shows; an open one can be printed as a blank.</summary>
    public async Task<StatementDto> GetAsync(int id, CancellationToken cancellationToken)
    {
        var statement = await LoadAsync(id, cancellationToken);
        var item = statement.TeachingAssignment.CurriculumItem;
        var header = await db.Assessments.AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new
            {
                Subject = a.TeachingAssignment.CurriculumItem.Subject.Name,
                Faculty = a.TeachingAssignment.Group.Specialty.Department.Faculty.Name,
                SpecialtyCode = a.TeachingAssignment.Group.Specialty.Code,
                Specialty = a.TeachingAssignment.Group.Specialty.Name,
                Group = a.TeachingAssignment.Group.Name,
                Year = a.TeachingAssignment.Semester.AcademicYear.Name,
                Semester = a.TeachingAssignment.Semester.Number,
                Teacher = (a.TeachingAssignment.Teacher.LastName + " " + a.TeachingAssignment.Teacher.FirstName
                    + " " + a.TeachingAssignment.Teacher.MiddleName).Trim()
            })
            .SingleAsync(cancellationToken);
        var examiners = await db.Grades
            .Where(g => g.AssessmentId == id)
            .Select(g => (g.Teacher.LastName + " " + g.Teacher.FirstName + " " + g.Teacher.MiddleName).Trim())
            .Distinct()
            .OrderBy(name => name)
            .ToListAsync(cancellationToken);
        var rows = await RowsAsync(statement, cancellationToken);

        return new StatementDto(
            statement.Id,
            GradeTexts.Title(statement.Kind),
            statement.Kind,
            statement.Attempt,
            statement.Date,
            statement.ClosedAt,
            statement.ControlForm.Name,
            statement.ControlForm.IsPassFail,
            header.Subject,
            item.LectureHours + item.PracticeHours + item.SeminarHours + item.LabHours + item.ConsultationHours
                + item.CreditHours + item.ExamHours + item.RatingHours + item.OtherHours + item.SelfStudyHours,
            header.Faculty,
            header.SpecialtyCode,
            header.Specialty,
            header.Group,
            (item.Semester + 1) / 2,
            header.Year,
            header.Semester,
            examiners.Count > 0 ? examiners : [header.Teacher],
            rows,
            new GradeTotalsDto(
                rows.Count(r => r.Score == 5),
                rows.Count(r => r.Score == 4),
                rows.Count(r => r.Score == 3),
                rows.Count(r => r.Score == 2),
                rows.Count(r => r.IsPassed == true),
                rows.Count(r => r.IsPassed == false),
                rows.Count(r => r.IsAbsent)));
    }

    private async Task<IReadOnlyList<StatementRowDto>> RowsAsync(
        Assessment statement, CancellationToken cancellationToken)
    {
        var id = statement.Id;
        var students = await roster.Of(statement)
            .AsNoTracking()
            .OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ThenBy(s => s.MiddleName).ThenBy(s => s.Id)
            .Select(s => new
            {
                s.Id,
                Name = (s.LastName + " " + s.FirstName + " " + s.MiddleName).Trim(),
                Score = s.Grades.Where(g => g.AssessmentId == id).Select(g => g.Score).FirstOrDefault(),
                IsPassed = s.Grades.Where(g => g.AssessmentId == id).Select(g => g.IsPassed).FirstOrDefault(),
                IsAbsent = s.Grades.Any(g => g.AssessmentId == id && g.IsAbsent)
            })
            .ToListAsync(cancellationToken);

        return students
            .Select((s, index) => new StatementRowDto(
                index + 1, s.Id, s.Name, s.Score, s.IsPassed, s.IsAbsent,
                GradeTexts.Of(s.Score, s.IsPassed, s.IsAbsent)))
            .ToList();
    }

    private async Task EnsureCompleteAsync(Assessment statement, CancellationToken cancellationToken)
    {
        var id = statement.Id;
        var missing = await roster.Of(statement)
            .Where(s => !s.Grades.Any(g => g.AssessmentId == id))
            .OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ThenBy(s => s.Id)
            .Select(s => (s.LastName + " " + s.FirstName + " " + s.MiddleName).Trim())
            .ToListAsync(cancellationToken);
        if (missing.Count > 0)
        {
            var names = string.Join(", ", missing.Take(NamesShown));
            var more = missing.Count > NamesShown ? $" и ещё {missing.Count - NamesShown}" : "";
            throw new AppException(StatusCodes.Status409Conflict, ErrorKeys.StatementIncomplete,
                new Dictionary<string, string[]> { ["grades"] = [$"Нет результата: {names}{more}"] });
        }

        if (!await db.Grades.AnyAsync(g => g.AssessmentId == id, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.StatementIncomplete);
        }
    }

    private async Task<Assessment> LoadAsync(int id, CancellationToken cancellationToken)
    {
        var assessment = await scope.LoadAsync(id, cancellationToken);
        return AssessmentKinds.WithStatement.Contains(assessment.Kind)
            ? assessment
            : throw AppException.Conflict(ErrorKeys.NoStatement);
    }
}
