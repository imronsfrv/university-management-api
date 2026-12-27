using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Grading;
using UniversityManagement.Api.Services.TestData.Model;

namespace UniversityManagement.Api.Services.TestData.Sections;

/// <summary>
/// Marks and modules of every semester, closed statements with retakes of the finished ones, and one
/// statement of this semester that is still being filled in.
/// </summary>
public class GradingSection(TestDataSession session, TestUniversity university) : ITestDataSection
{
    private const string MarkForm = "Контрольная работа";
    private const int ModuleCourses = 2;
    private const double AbsenceChance = 0.04;

    // In days: from the start of the semester, and of the retakes from the first time.
    private static readonly int[] MarkDays = [30, 75];
    private const int ModuleDay = 60;
    private static readonly int[] RetakeDays = [20, 35];

    // How much harder the students try each time.
    private const double RetakeBonus = 0.5;

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        var markForm = await session.RunAsync((AppDbContext db) => db.ControlForms
            .Where(f => f.Name == MarkForm)
            .Select(f => f.Id)
            .SingleAsync(cancellationToken));

        foreach (var assignment in university.Assignments)
        {
            var (start, end) = university.Calendar.Dates(assignment.Group.AdmissionYear, assignment.PlanSemester);
            switch (assignment.LoadType)
            {
                case LoadType.Lecture when assignment.Course < ModuleCourses:
                    await GiveMarksAsync(assignment, AssessmentKind.Module, "Модуль1", start.AddDays(ModuleDay),
                        markForm, cancellationToken);
                    break;
                case LoadType.Practice or LoadType.Seminar or LoadType.Lab:
                    for (var index = 0; index < MarkDays.Length; index++)
                    {
                        await GiveMarksAsync(assignment, AssessmentKind.Current, $"Работа{index + 1}",
                            start.AddDays(MarkDays[index] + assignment.Course), markForm, cancellationToken);
                    }

                    break;
            }

            if (end < university.Calendar.Today)
            {
                await AddStatementsAsync(assignment, end, markForm, cancellationToken);
            }
        }

        await AddOpenStatementAsync(cancellationToken);
    }

    private async Task GiveMarksAsync(
        TestAssignment assignment, AssessmentKind kind, string name, DateOnly date, int controlFormId,
        CancellationToken cancellationToken)
    {
        if (date > university.Calendar.Today)
        {
            return;
        }

        session.Clock.MoveTo(date);
        var id = await session.CreateAsync<AssessmentDto, AssessmentQuery, AssessmentRequest>(
            new(assignment.Id, kind, date, name, controlFormId), cancellationToken);
        await GradeAsync(id, new Difficulty(), cancellationToken);
    }

    /// <summary>The exam or the credit, and the coursework if there is one.</summary>
    private async Task AddStatementsAsync(
        TestAssignment assignment, DateOnly semesterEnd, int courseworkForm, CancellationToken cancellationToken)
    {
        var course = TestCourses.All[assignment.Course];
        if (assignment.LoadType == course.Control)
        {
            await PassAsync(
                new(assignment.Id, AssessmentKind.Final, semesterEnd.AddDays(-20 + assignment.Course * 3)),
                new Difficulty(course.ControlForm == TestCourses.Credit, IsHard: assignment.Course == TestCourses.StreamCourse),
                cancellationToken);
        }
        else if (assignment.LoadType == LoadType.Practice
            && TestCourses.HasCoursework(assignment.Course, assignment.PlanSemester))
        {
            await PassAsync(
                new(assignment.Id, AssessmentKind.Coursework, semesterEnd.AddDays(-25), "Курсовая работа", courseworkForm),
                new Difficulty(), cancellationToken);
        }
    }

    /// <summary>The first time and the retakes, while there are those who have not passed.</summary>
    private async Task PassAsync(AssessmentRequest request, Difficulty difficulty, CancellationToken cancellationToken)
    {
        session.Clock.MoveTo(request.Date);
        var id = await session.CreateAsync<AssessmentDto, AssessmentQuery, AssessmentRequest>(
            request, cancellationToken);
        var everyonePassed = await GradeAsync(id, difficulty, cancellationToken);
        await CloseAsync(id, cancellationToken);

        for (var retake = 0; retake < RetakeDays.Length && !everyonePassed; retake++)
        {
            var date = request.Date.AddDays(RetakeDays[retake]);
            if (date > university.Calendar.Today)
            {
                return;
            }

            session.Clock.MoveTo(date);
            var previousId = id;
            id = await session.RunAsync((StatementService service) =>
                service.RetakeAsync(previousId, new RetakeRequest(date), cancellationToken));
            everyonePassed = await GradeAsync(
                id, difficulty with { Bonus = RetakeBonus * (retake + 1) }, cancellationToken);
            await CloseAsync(id, cancellationToken);
        }
    }

    /// <summary>Somebody has passed a credit before the others: half of the list is still empty.</summary>
    private async Task AddOpenStatementAsync(CancellationToken cancellationToken)
    {
        var calendar = university.Calendar;
        if (TestDataCalendar.End(calendar.Year, calendar.CurrentNumber) < calendar.Today)
        {
            return;
        }

        var group = university.Groups[0];
        var assignment = university.Assignments.Last(a => a.Group == group && a.LoadType == LoadType.Credit);
        session.Clock.MoveTo(calendar.Today);
        var id = await session.CreateAsync<AssessmentDto, AssessmentQuery, AssessmentRequest>(
            new(assignment.Id, AssessmentKind.Final, calendar.Today), cancellationToken);
        await GradeAsync(id, new Difficulty(IsPassFail: true), cancellationToken, share: 0.5);
    }

    /// <returns>Whether all of the list have passed.</returns>
    private async Task<bool> GradeAsync(
        int assessmentId, Difficulty difficulty, CancellationToken cancellationToken, double share = 1)
    {
        var sheet = await session.RunAsync((GradeSheetService service) =>
            service.GetAsync(assessmentId, cancellationToken));
        var grades = sheet.Students
            .Take((int)Math.Ceiling(sheet.Students.Count * share))
            .Select(row => Grade(row.StudentId, difficulty))
            .ToList();
        await session.RunAsync((GradeSheetService service) =>
            service.SaveAsync(assessmentId, new GradeSheetRequest(grades), cancellationToken));

        return grades.All(g => g.IsPassed == true || g.Score >= 3);
    }

    /// <summary>
    /// Mostly luck, but the accounts of the two students always show the same: the first one comes to
    /// everything, the second one never passes what is hard and so has debts.
    /// </summary>
    private GradeMarkRequest Grade(int studentId, Difficulty difficulty)
    {
        var isGood = studentId == university.StudentIds[StudentSection.GoodStudent - 1];
        var isWeak = studentId == university.StudentIds[StudentSection.WeakStudent - 1];
        if (university.Random.NextDouble() < AbsenceChance && !isGood)
        {
            return new GradeMarkRequest(studentId, IsAbsent: true);
        }

        var level = university.Levels[studentId] + difficulty.Bonus + university.Random.NextDouble() * 1.6 - 0.8;
        var score = isWeak && difficulty.IsHard ? (byte)2 : (byte)Math.Clamp(Math.Round(level), 2, 5);
        return difficulty.IsPassFail
            ? new GradeMarkRequest(studentId, IsPassed: score >= 3)
            : new GradeMarkRequest(studentId, score);
    }

    private Task<bool> CloseAsync(int assessmentId, CancellationToken cancellationToken) =>
        session.RunAsync(async (StatementService service) =>
        {
            await service.CloseAsync(assessmentId, cancellationToken);
            return true;
        });

    /// <param name="IsPassFail">A pass or a fail instead of a mark.</param>
    /// <param name="Bonus">How much better the students are prepared.</param>
    /// <param name="IsHard">The weak student does not pass it.</param>
    private sealed record Difficulty(bool IsPassFail = false, double Bonus = 0, bool IsHard = false);
}
