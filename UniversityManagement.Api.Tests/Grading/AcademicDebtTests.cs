using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Grading;

[Collection(nameof(DatabaseCollection))]

public class AcademicDebtTests(TestDatabase database) : GradingApiTest(database)
{
    private static readonly DateOnly DuringSemester = new(2026, 12, 1);
    private static readonly DateOnly AfterSemester = new(2027, 1, 15);

    [Fact]
    public async Task A_debt_is_a_failed_or_missed_last_attempt()
    {
        var course = await CourseAsync();
        var passed = await StudentAsync(course.Group.Id);
        var failed = await StudentAsync(course.Group.Id);
        var absent = await StudentAsync(course.Group.Id);
        var exam = await ExamAsync(course);
        await CloseAsync(course.Teacher, exam.Id, Mark(passed, 3), Mark(failed, 2), Absent(absent));

        var before = await DebtsAsync(DuringSemester, course);
        var retake = await RetakeAsync(course.Teacher, exam.Id, Day.AddDays(7));
        await GradeAsync(course.Teacher, retake.Id, Mark(failed, 3), Mark(absent, 2));
        var after = Assert.Single(await DebtsAsync(DuringSemester, course));

        Assert.Equal(
            new[] { (failed.Id, AcademicDebtReason.Failed), (absent.Id, AcademicDebtReason.Absent) }.Order(),
            before.Select(d => (d.StudentId, d.Reason)).Order());
        Assert.All(before, d => Assert.Equal((AssessmentKind.Final, 2), (d.Kind, d.AttemptsLeft)));
        Assert.Equal((absent.Id, AcademicDebtReason.Failed, 1), (after.StudentId, after.Reason, after.AttemptsLeft));
        Assert.Equal(((byte?)2, Day.AddDays(7)), (after.LastAttempt, after.LastDate));
    }

    [Fact]
    public async Task A_missing_result_is_a_debt_once_the_semester_is_over()
    {
        var course = await CourseAsync(coursework: true);
        var student = await StudentAsync(course.Group.Id);
        var onLeave = await StudentAsync(course.Group.Id);
        await OrderAsync(onLeave.Id, StudentMovementType.AcademicLeave, Day);
        var expelled = await StudentAsync(course.Group.Id);
        await OrderAsync(expelled.Id, StudentMovementType.Expelled, Day);

        var during = await DebtsAsync(DuringSemester, course);
        var after = await DebtsAsync(AfterSemester, course);
        var filtered = await DebtsAsync(AfterSemester, course, "&reason=Failed");

        Assert.Empty(during);
        Assert.Equal([AssessmentKind.Final, AssessmentKind.Coursework], after.Select(d => d.Kind));
        Assert.All(after, d => Assert.Equal(
            (student.Id, AcademicDebtReason.NotGraded, 3), (d.StudentId, d.Reason, d.AttemptsLeft)));
        Assert.Empty(filtered);
    }

    [Fact]
    public async Task Semesters_before_the_student_came_are_not_a_debt()
    {
        var course = await CourseAsync();
        var second = await PostAsync<DTOs.Curricula.CurriculumItemDto>(course.Office, "curriculumItems",
            await ItemRequestAsync(course.Office, course.Item.CurriculumId, Hours(lecture: 30), semester: 2));
        // An order cannot be dated ahead, so the student is moved to the second semester directly.
        var student = await StudentAsync(course.Group.Id);
        await using (var context = Database.CreateContext())
        {
            context.Enrollments.Single(e => e.StudentId == student.Id).EnrolledOn = new DateOnly(2027, 2, 1);
            await context.SaveChangesAsync();
        }

        var debt = Assert.Single(await DebtsAsync(new DateOnly(2027, 7, 15), course));

        Assert.Equal((second.SubjectId, 2), (debt.SubjectId, debt.PlanSemester));
    }

    [Fact]
    public async Task A_transfer_keeps_what_has_been_passed()
    {
        var course = await CourseAsync();
        var student = await StudentAsync(course.Group.Id);
        var exam = await ExamAsync(course);
        await CloseAsync(course.Teacher, exam.Id, Mark(student, 4));
        var sibling = await SiblingAsync(course.Group);
        await TransferAsync(student.Id, sibling.Id, Day.AddDays(1));

        var debts = await DebtsAsync(AfterSemester, course with { Group = sibling });

        Assert.Empty(debts);
    }

    /// <summary>The debts of the group as an administrator sees them on that day.</summary>
    private async Task<IReadOnlyList<AcademicDebtDto>> DebtsAsync(DateOnly day, Course course, string query = "")
    {
        var clock = new TestClock();
        clock.Advance(day.ToDateTime(new TimeOnly(12, 0)) - DateTime.UtcNow);
        await using var host = await ApiHost.StartAsync(Database, clock);
        // The lifetime of a token is checked by the real time, so it comes from the usual host.
        using var admin = await SignInAsync("Admin");
        using var client = host.ClientFor(admin.DefaultRequestHeaders.Authorization!.Parameter!);
        return await ListAsync<AcademicDebtDto>(client, $"academicDebts?groupId={course.Group.Id}{query}");
    }
}
