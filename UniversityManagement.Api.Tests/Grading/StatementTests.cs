using System.Net;
using System.Text.Json;
using System.Net.Http.Json;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Grading;

[Collection(nameof(DatabaseCollection))]

public class StatementTests(TestDatabase database) : GradingApiTest(database)
{
    [Fact]
    public async Task A_statement_is_closed_when_everybody_has_a_result_and_opened_by_an_administrator()
    {
        var course = await CourseAsync();
        var first = await StudentAsync(course.Group.Id);
        var second = await StudentAsync(course.Group.Id);
        var admin = await SignInAsync("Admin");
        var exam = await ExamAsync(course);
        await GradeAsync(course.Teacher, exam.Id, Mark(first, 5));

        var early = await TryCloseAsync(course.Teacher, exam.Id);
        var closed = await CloseAsync(course.Teacher, exam.Id, Absent(second));
        var change = await TryGradeAsync(course.Teacher, exam.Id, Mark(first, 4));
        var delete = await course.Teacher.DeleteAsync($"/api/v1/assessments/{exam.Id}");
        var rename = await course.Teacher.PutAsJsonAsync(
            $"/api/v1/assessments/{exam.Id}", ExamRequest(course) with { Name = "Другое" }, Json);
        var closeAgain = await TryCloseAsync(course.Teacher, exam.Id);
        var reopenByTeacher = await TryReopenAsync(course.Teacher, exam.Id);
        var reopened = await ResponseAssert.OkAsync<AssessmentDto>(await TryReopenAsync(admin, exam.Id), Json);
        var reopenAgain = await TryReopenAsync(admin, exam.Id);
        var corrected = await GradeAsync(course.Teacher, exam.Id, Mark(first, 4));

        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        var problem = await early.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("statement_incomplete", problem.GetProperty("code").GetString());
        Assert.Contains(second.LastName, problem.GetProperty("errors").GetProperty("grades")[0].GetString());
        Assert.NotNull(closed.ClosedAt);
        Assert.False(closed.Actions.CanEdit);
        Assert.Equal(new AssessmentActionsDto(false, false, false, true), closed.Grading);
        foreach (var response in new[] { change, delete, rename, closeAgain })
        {
            await ResponseAssert.ProblemAsync(response, HttpStatusCode.Conflict, "statement_closed");
        }

        Assert.Equal(HttpStatusCode.Forbidden, reopenByTeacher.StatusCode);
        Assert.Null(reopened.ClosedAt);
        await ResponseAssert.ProblemAsync(reopenAgain, HttpStatusCode.Conflict, "statement_not_closed");
        Assert.Equal((byte)4, Row(corrected, first).Score);
    }

    [Fact]
    public async Task Those_who_have_not_passed_get_two_retakes()
    {
        var course = await CourseAsync();
        var passed = await StudentAsync(course.Group.Id);
        var failed = await StudentAsync(course.Group.Id);
        var absent = await StudentAsync(course.Group.Id);
        var exam = await ExamAsync(course);

        var open = await TryRetakeAsync(course.Teacher, exam.Id, Day.AddDays(7));
        await CloseAsync(course.Teacher, exam.Id, Mark(passed, 3), Mark(failed, 2), Absent(absent));
        var early = await TryRetakeAsync(course.Teacher, exam.Id, Day.AddDays(-1));
        var second = await RetakeAsync(course.Teacher, exam.Id, Day.AddDays(7));
        var twice = await TryRetakeAsync(course.Teacher, exam.Id, Day.AddDays(8));
        var listed = await SheetAsync(course.Teacher, second.Id);
        await CloseAsync(course.Teacher, second.Id, Mark(failed, 4), Mark(absent, 2));
        var third = await RetakeAsync(course.Teacher, second.Id, Day.AddDays(14));
        var last = await CloseAsync(course.Teacher, third.Id, Absent(absent));
        var fourth = await TryRetakeAsync(course.Teacher, third.Id, Day.AddDays(21));
        var history = await ListAsync<GradeDto>(
            course.Teacher, $"grades?studentId={absent.Id}&sortBy=date");

        await ResponseAssert.ProblemAsync(open, HttpStatusCode.Conflict, "statement_not_closed");
        await ResponseAssert.ProblemAsync(early, HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(twice, HttpStatusCode.Conflict, "retake_exists");
        await ResponseAssert.ProblemAsync(fourth, HttpStatusCode.Conflict, "no_attempts_left");
        Assert.Equal(
            new[] { failed.Id, absent.Id }.Order(), listed.Students.Select(s => s.StudentId).Order());
        Assert.Equal((2, 3), (second.Attempt, third.Attempt));
        Assert.False(last.Grading.CanRetake);
        Assert.Equal([1, 2, 3], history.Select(g => (int)g.Attempt));
    }

    [Fact]
    public async Task Nobody_retakes_what_everybody_has_passed()
    {
        var course = await CourseAsync();
        var student = await StudentAsync(course.Group.Id);
        var exam = await ExamAsync(course);
        await CloseAsync(course.Teacher, exam.Id, Mark(student, 5));

        var response = await TryRetakeAsync(course.Teacher, exam.Id, Day.AddDays(7));
        var closed = await ListAsync<AssessmentDto>(course.Teacher, "assessments?isClosed=true");
        var open = await ListAsync<AssessmentDto>(course.Teacher, "assessments?isClosed=false");

        Assert.Equal(exam.Id, Assert.Single(closed).Id);
        Assert.Empty(open);
        await ResponseAssert.ProblemAsync(response, HttpStatusCode.Conflict, "nobody_to_retake");
    }

    [Fact]
    public async Task A_result_with_a_retake_after_it_stays_failed()
    {
        var course = await CourseAsync();
        var student = await StudentAsync(course.Group.Id);
        var admin = await SignInAsync("Admin");
        var exam = await ExamAsync(course);
        await CloseAsync(course.Teacher, exam.Id, Mark(student, 2));
        var retake = await RetakeAsync(course.Teacher, exam.Id, Day.AddDays(7));
        await GradeAsync(course.Teacher, retake.Id, Mark(student, 4));
        (await TryReopenAsync(admin, exam.Id)).EnsureSuccessStatusCode();

        var raised = await TryGradeAsync(course.Teacher, exam.Id, Mark(student, 5));
        var removed = await TryGradeAsync(course.Teacher, exam.Id, new GradeMarkRequest(student.Id));
        var absent = await GradeAsync(course.Teacher, exam.Id, Absent(student));

        await ResponseAssert.ProblemAsync(raised, HttpStatusCode.Conflict, "grade_has_retake");
        await ResponseAssert.ProblemAsync(removed, HttpStatusCode.Conflict, "grade_has_retake");
        Assert.True(Row(absent, student).IsAbsent);
    }

    [Fact]
    public async Task A_student_who_passed_before_a_transfer_is_not_graded_again()
    {
        var course = await CourseAsync();
        var student = await StudentAsync(course.Group.Id);
        var exam = await ExamAsync(course);
        await CloseAsync(course.Teacher, exam.Id, Mark(student, 4));
        var sibling = await SiblingAsync(course.Group);
        var classmate = await StudentAsync(sibling.Id);
        await TransferAsync(student.Id, sibling.Id, Day.AddDays(1));
        var lecture = await LectureAsync(course.Office, sibling, course.Item);
        var teacher = await TeacherAsync(lecture.TeacherId);
        var other = await PostAsync<AssessmentDto>(teacher, "assessments",
            new AssessmentRequest(lecture.Id, AssessmentKind.Final, Day.AddDays(2)));

        var sheet = await SheetAsync(teacher, other.Id);
        var closed = await SheetAsync(course.Teacher, exam.Id);

        Assert.Equal(classmate.Id, Assert.Single(sheet.Students).StudentId);
        Assert.Equal((byte)4, Row(closed, student).Score);
    }

    [Fact]
    public async Task A_printed_statement_has_the_header_the_results_and_the_totals()
    {
        var course = await CourseAsync();
        var excellent = await StudentAsync(course.Group.Id);
        var failed = await StudentAsync(course.Group.Id);
        var absent = await StudentAsync(course.Group.Id);
        var exam = await ExamAsync(course);
        var check = await CheckAsync(course);
        var blank = await GetAsync<StatementDto>(course.Teacher, $"assessments/{exam.Id}/statement");
        await CloseAsync(course.Teacher, exam.Id, Mark(excellent, 5), Mark(failed, 2), Absent(absent));

        var statement = await GetAsync<StatementDto>(course.Teacher, $"assessments/{exam.Id}/statement");
        var none = await course.Teacher.GetAsync($"/api/v1/assessments/{check.Id}/statement");

        Assert.Equal((0, 3), (blank.Totals.Total, blank.Students.Count));
        Assert.Equal([course.Assignment.TeacherName], blank.Examiners);
        Assert.Equal(
            (course.Item.SubjectName, course.Group.Name, "2026/2027", 1, 1, 90),
            (statement.SubjectName, statement.GroupName, statement.AcademicYearName, statement.SemesterNumber,
                statement.Course, statement.Hours));
        Assert.Equal([1, 2, 3], statement.Students.Select(s => s.Number));
        Assert.Equal("отлично", statement.Students.Single(s => s.StudentId == excellent.Id).Result);
        Assert.Equal("неявка", statement.Students.Single(s => s.StudentId == absent.Id).Result);
        Assert.Equal((3, 3.5, 33.3, 50),
            (statement.Totals.Total, statement.Totals.Average, statement.Totals.SuccessPercent,
                statement.Totals.QualityPercent));
        await ResponseAssert.ProblemAsync(none, HttpStatusCode.Conflict, "no_statement");
    }
}
