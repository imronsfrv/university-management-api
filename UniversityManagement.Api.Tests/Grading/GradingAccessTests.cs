using System.Net;
using System.Net.Http.Json;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Grading;

[Collection(nameof(DatabaseCollection))]

public class GradingAccessTests(TestDatabase database) : GradingApiTest(database)
{
    [Fact]
    public async Task An_exam_belongs_to_every_teacher_of_the_subject_and_a_check_to_its_own()
    {
        var course = await CourseAsync();
        var student = await StudentAsync(course.Group.Id);
        var lab = await LabAsync(course.Office, course.Group, course.Item, 1);
        var colleague = await TeacherAsync(lab.TeacherId);
        var stranger = await TeacherAsync(await TeacherIdAsync(course.Group));
        var exam = await ExamAsync(course);
        var check = await CheckAsync(course);

        var byColleague = await GradeAsync(colleague, exam.Id, Mark(student, 5));
        var grade = Assert.Single(await ListAsync<GradeDto>(colleague, $"grades?studentId={student.Id}"));
        var foreignCheck = await TryGradeAsync(colleague, check.Id, Mark(student, 5));
        var createdForOther = await colleague.PostAsJsonAsync(
            "/api/v1/assessments", await CheckRequestAsync(course.Assignment.Id), Json);
        var byStranger = await TryGradeAsync(stranger, exam.Id, Mark(student, 5));
        var byOffice = await course.Office.GetAsync($"/api/v1/assessments/{exam.Id}/grades");

        Assert.True(byColleague.CanEdit);
        Assert.Equal(lab.TeacherId, grade.TeacherId);
        Assert.Equal(HttpStatusCode.NotFound, foreignCheck.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, createdForOther.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, byStranger.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byOffice.StatusCode);
    }

    [Fact]
    public async Task A_dean_reads_the_results_of_the_faculty_and_changes_nothing()
    {
        var course = await CourseAsync();
        var student = await StudentAsync(course.Group.Id);
        var exam = await ExamAsync(course);
        await GradeAsync(course.Teacher, exam.Id, Mark(student, 2));
        var dean = await SignInAsync("DeanOffice", await FacultyOfAsync(course.Group));
        var foreignDean = await SignInAsync(
            "DeanOffice", await FacultyOfAsync(await TestStructure.CreateGroupAsync(Database)));

        var seen = await GetAsync<AssessmentDto>(dean, $"assessments/{exam.Id}");
        var sheet = await SheetAsync(dean, exam.Id);
        var debts = await ListAsync<AcademicDebtDto>(dean, "academicDebts");
        var change = await TryGradeAsync(dean, exam.Id, Mark(student, 5));
        var close = await TryCloseAsync(dean, exam.Id);
        var foreign = await foreignDean.GetAsync($"/api/v1/assessments/{exam.Id}/grades");
        var query = $"studentId={student.Id}";

        Assert.False(seen.Actions.CanEdit);
        Assert.Equal(AssessmentActionsDto.None, seen.Grading);
        Assert.Equal((false, (byte?)2), (sheet.CanEdit, Row(sheet, student).Score));
        Assert.Equal(student.Id, Assert.Single(debts).StudentId);
        Assert.Equal(HttpStatusCode.Forbidden, change.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, close.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Empty(await ListAsync<GradeDto>(foreignDean, $"grades?{query}"));
        Assert.Empty(await StatisticsAsync(foreignDean, "students", query));
        Assert.Empty(await ListAsync<AcademicDebtDto>(foreignDean, $"academicDebts?{query}"));
    }

    [Fact]
    public async Task A_student_sees_only_their_own_results_and_debts()
    {
        var course = await CourseAsync();
        var first = await StudentAsync(course.Group.Id);
        var second = await StudentAsync(course.Group.Id);
        var exam = await ExamAsync(course);
        await GradeAsync(course.Teacher, exam.Id, Mark(first, 2), Mark(second, 2));
        var account = await AccountOfAsync(first.Id);
        var query = $"groupId={course.Group.Id}";

        var grades = await ListAsync<GradeDto>(account, $"grades?{query}");
        var students = await StatisticsAsync(account, "students", query);
        var subjects = await StatisticsAsync(account, "subjects", query);
        var groups = await StatisticsAsync(account, "groups", query);
        var debts = await ListAsync<AcademicDebtDto>(account, $"academicDebts?{query}");
        var assessments = await ListAsync<AssessmentDto>(account, $"assessments?{query}");
        var sheet = await account.GetAsync($"/api/v1/assessments/{exam.Id}/grades");
        var statement = await account.GetAsync($"/api/v1/assessments/{exam.Id}/statement");
        var change = await TryGradeAsync(account, exam.Id, Mark(first, 5));

        Assert.Equal(first.Id, Assert.Single(grades).StudentId);
        Assert.Equal(first.Id, Assert.Single(students).Id);
        Assert.Equal(1, Assert.Single(subjects).Totals.Total);
        Assert.Empty(groups);
        Assert.Equal(first.Id, Assert.Single(debts).StudentId);
        Assert.Empty(assessments);
        Assert.Equal(HttpStatusCode.NotFound, sheet.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, statement.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, change.StatusCode);
    }

    [Fact]
    public async Task A_dean_sees_what_a_student_brought_from_another_faculty()
    {
        var course = await CourseAsync();
        var student = await StudentAsync(course.Group.Id);
        var exam = await ExamAsync(course);
        await CloseAsync(course.Teacher, exam.Id, Mark(student, 4));
        var newGroup = await GroupAsync();
        await TransferAsync(student.Id, newGroup.Id, Day.AddDays(1));
        var dean = await SignInAsync("DeanOffice", await FacultyOfAsync(newGroup));

        var grades = await ListAsync<GradeDto>(dean, "grades");
        var students = await StatisticsAsync(dean, "students", "");
        var groups = await StatisticsAsync(dean, "groups", "");
        var sheet = await dean.GetAsync($"/api/v1/assessments/{exam.Id}/grades");

        Assert.Equal((byte)4, Assert.Single(grades).Score);
        Assert.Equal(4, Assert.Single(students).Totals.Average);
        Assert.Empty(groups);
        Assert.Equal(HttpStatusCode.NotFound, sheet.StatusCode);
    }
}
