using System.Net;
using System.Net.Http.Json;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Grading;

[Collection(nameof(DatabaseCollection))]

public class AssessmentTests(TestDatabase database) : GradingApiTest(database)
{
    private const string Url = "/api/v1/assessments";

    [Fact]
    public async Task An_exam_takes_its_form_from_the_curriculum_and_is_the_only_one()
    {
        var course = await CourseAsync("Зачёт");
        var otherForm = ExamRequest(course) with { ControlFormId = await FormAsync("Экзамен") };

        var wrongForm = await course.Teacher.PostAsJsonAsync(Url, otherForm, Json);
        var exam = await ExamAsync(course);
        var second = await course.Teacher.PostAsJsonAsync(Url, ExamRequest(course, Day.AddDays(1)), Json);

        await ResponseAssert.ProblemAsync(wrongForm, HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(second, HttpStatusCode.Conflict, "statement_exists");
        Assert.Equal(("Зачёт", "Зачёт", true), (exam.Name, exam.ControlFormName, exam.IsPassFail));
        Assert.Equal((1, null, false), (exam.Attempt, exam.ClosedAt, exam.HasGrades));
        Assert.True(exam.Actions is { CanEdit: true, CanDelete: true });
        Assert.Equal(new AssessmentActionsDto(true, false, false, false), exam.Grading);
    }

    [Fact]
    public async Task A_coursework_is_graded_only_when_the_curriculum_has_it()
    {
        var without = await CourseAsync();
        var with = await CourseAsync(coursework: true);
        var formId = await FormAsync("Курсовая работа");
        AssessmentRequest Request(Course course) =>
            new(course.Assignment.Id, AssessmentKind.Coursework, Day, null, formId);

        var refused = await without.Teacher.PostAsJsonAsync(Url, Request(without), Json);
        var coursework = await PostAsync<AssessmentDto>(with.Teacher, "assessments", Request(with));
        var exam = await ExamAsync(with);

        await ResponseAssert.ProblemAsync(refused, HttpStatusCode.BadRequest, "validation_failed");
        Assert.Equal("Курсовая работа", coursework.Name);
        Assert.NotEqual(coursework.Id, exam.Id);
    }

    [Fact]
    public async Task Everyday_marks_need_a_name_a_form_and_a_day_of_the_semester()
    {
        var course = await CourseAsync();
        var request = await CheckRequestAsync(course.Assignment.Id);

        foreach (var wrong in new[]
        {
            request with { Name = " " },
            request with { ControlFormId = null },
            request with { Date = new DateOnly(2026, 8, 31) },
            request with { Date = new DateOnly(2026, 12, 31) }
        })
        {
            await ResponseAssert.ProblemAsync(
                await course.Teacher.PostAsJsonAsync(Url, wrong, Json),
                HttpStatusCode.BadRequest, "validation_failed");
        }

        var first = await PostAsync<AssessmentDto>(course.Teacher, "assessments", request);
        var second = await PostAsync<AssessmentDto>(course.Teacher, "assessments", request);
        var found = await ListAsync<AssessmentDto>(
            course.Teacher, $"assessments?groupId={course.Group.Id}&kind=Current&sortBy=name");

        Assert.Equal([first.Id, second.Id], found.Select(a => a.Id));
    }

    [Fact]
    public async Task Once_there_are_results_only_the_name_changes()
    {
        var course = await CourseAsync();
        var student = await StudentAsync(course.Group.Id);
        var check = await CheckAsync(course);
        var request = await CheckRequestAsync(course.Assignment.Id);
        await GradeAsync(course.Teacher, check.Id, Mark(student, 4));
        var url = $"{Url}/{check.Id}";

        var moved = await course.Teacher.PutAsJsonAsync(url, request with { Date = Day.AddDays(1) }, Json);
        var otherKind = await course.Teacher.PutAsJsonAsync(
            url, request with { Kind = AssessmentKind.Module }, Json);
        var deleted = await course.Teacher.DeleteAsync(url);
        var renamed = await ResponseAssert.OkAsync<AssessmentDto>(
            await course.Teacher.PutAsJsonAsync(url, request with { Name = "Опрос" }, Json), Json);
        await GradeAsync(course.Teacher, check.Id, new GradeMarkRequest(student.Id));
        var deletedLater = await course.Teacher.DeleteAsync(url);

        await ResponseAssert.ProblemAsync(moved, HttpStatusCode.Conflict, "assessment_has_grades");
        await ResponseAssert.ProblemAsync(otherKind, HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(deleted, HttpStatusCode.Conflict, "assessment_has_grades");
        Assert.Equal("Опрос", renamed.Name);
        Assert.False(renamed.Actions.CanDelete);
        Assert.Equal(HttpStatusCode.NoContent, deletedLater.StatusCode);
    }

    [Fact]
    public async Task The_curriculum_keeps_the_form_of_a_subject_with_a_statement()
    {
        var course = await CourseAsync(coursework: true);
        var item = course.Item;
        var request = new CurriculumItemRequest(
            item.CurriculumId, item.SubjectId, item.Semester, item.ControlFormId, true, item.Hours);
        await ExamAsync(course);
        var url = $"/api/v1/curriculumItems/{item.Id}";

        var otherForm = await course.Office.PutAsJsonAsync(
            url, request with { ControlFormId = await FormAsync("Зачёт") }, Json);
        var noCoursework = await course.Office.PutAsJsonAsync(url, request with { HasCoursework = false }, Json);

        await ResponseAssert.ProblemAsync(otherForm, HttpStatusCode.Conflict, "curriculum_item_has_statement");
        Assert.Equal(HttpStatusCode.OK, noCoursework.StatusCode);
    }
}
