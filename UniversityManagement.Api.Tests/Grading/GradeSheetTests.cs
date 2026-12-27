using System.Net;
using System.Net.Http.Json;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Grading;

[Collection(nameof(DatabaseCollection))]

public class GradeSheetTests(TestDatabase database) : GradingApiTest(database)
{
    [Fact]
    public async Task Results_are_given_changed_and_removed_one_student_at_a_time()
    {
        var course = await CourseAsync();
        var first = await StudentAsync(course.Group.Id);
        var second = await StudentAsync(course.Group.Id);
        var exam = await ExamAsync(course);
        await GradeAsync(course.Teacher, exam.Id, Mark(first, 5), Absent(second));

        var changed = await GradeAsync(course.Teacher, exam.Id, Mark(second, 3));
        var removed = await GradeAsync(course.Teacher, exam.Id, new GradeMarkRequest(first.Id));
        var again = await GradeAsync(course.Teacher, exam.Id, Mark(first, 4));
        var grades = await ListAsync<GradeDto>(course.Teacher, $"grades?assessmentId={exam.Id}");

        Assert.Equal((byte)5, Row(changed, first).Score);
        Assert.Equal(((byte?)3, false), (Row(changed, second).Score, Row(changed, second).IsAbsent));
        Assert.Null(Row(removed, first).Score);
        Assert.Equal((byte)4, Row(again, first).Score);
        Assert.Equal(2, grades.Count);
        Assert.All(grades, g => Assert.Equal(course.Assignment.TeacherId, g.TeacherId));
    }

    [Fact]
    public async Task A_wrong_result_is_refused()
    {
        var exams = await CourseAsync();
        var credits = await CourseAsync("Зачёт");
        var student = await StudentAsync(exams.Group.Id);
        var other = await StudentAsync(credits.Group.Id);
        var exam = await ExamAsync(exams);
        var credit = await ExamAsync(credits);

        foreach (var response in new[]
        {
            await TryGradeAsync(exams.Teacher, exam.Id),
            await TryGradeAsync(exams.Teacher, exam.Id, Mark(student, 1)),
            await TryGradeAsync(exams.Teacher, exam.Id, Mark(student, 6)),
            await TryGradeAsync(exams.Teacher, exam.Id, new GradeMarkRequest(student.Id, IsPassed: true)),
            await TryGradeAsync(exams.Teacher, exam.Id, new GradeMarkRequest(student.Id, 5, IsAbsent: true)),
            await TryGradeAsync(exams.Teacher, exam.Id, Mark(student, 5), Mark(student, 4)),
            await TryGradeAsync(exams.Teacher, exam.Id, Mark(other, 5)),
            await TryGradeAsync(credits.Teacher, credit.Id, Mark(other, 5))
        })
        {
            await ResponseAssert.ProblemAsync(response, HttpStatusCode.BadRequest, "validation_failed");
        }

        var passed = await GradeAsync(credits.Teacher, credit.Id, new GradeMarkRequest(other.Id, IsPassed: true));

        Assert.True(Row(passed, other).IsPassed);
        Assert.Null(Row(await SheetAsync(exams.Teacher, exam.Id), student).Score);
    }

    [Fact]
    public async Task Nobody_is_graded_before_the_day_of_the_exam()
    {
        var course = await CourseAsync();
        var student = await StudentAsync(course.Group.Id);
        var exam = await ExamAsync(course, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(30));

        var response = await TryGradeAsync(course.Teacher, exam.Id, Mark(student, 5));
        var sheet = await SheetAsync(course.Teacher, exam.Id);

        await ResponseAssert.ProblemAsync(response, HttpStatusCode.Conflict, "assessment_ahead");
        Assert.False(sheet.CanEdit);
        Assert.False(exam.Grading.CanGrade);
    }

    [Fact]
    public async Task The_list_has_the_subgroup_for_its_classes_and_the_whole_group_for_the_exam()
    {
        var course = await CourseAsync();
        var first = await StudentAsync(course.Group.Id);
        var second = await StudentAsync(course.Group.Id);
        var onLeave = await StudentAsync(course.Group.Id);
        await OrderAsync(onLeave.Id, StudentMovementType.AcademicLeave, Day);
        var lab = await LabAsync(course.Office, course.Group, course.Item, 1);
        var labTeacher = await TeacherAsync(lab.TeacherId);
        var admin = await SignInAsync("Admin");
        (await admin.PutAsJsonAsync($"/api/v1/teachingAssignments/{lab.Id}/students",
            new SubgroupListRequest([first.Id]), Json)).EnsureSuccessStatusCode();
        var check = await PostAsync<AssessmentDto>(
            labTeacher, "assessments", await CheckRequestAsync(lab.Id));
        var exam = await PostAsync<AssessmentDto>(
            labTeacher, "assessments", new AssessmentRequest(lab.Id, AssessmentKind.Final, Day));

        var ofSubgroup = await SheetAsync(labTeacher, check.Id);
        var ofGroup = await SheetAsync(labTeacher, exam.Id);

        Assert.Equal(first.Id, Assert.Single(ofSubgroup.Students).StudentId);
        Assert.Equal(
            new[] { first.Id, second.Id }.Order(), ofGroup.Students.Select(s => s.StudentId).Order());
        Assert.Equal(((byte?)1, null), (check.Subgroup, exam.Subgroup));
    }

    [Fact]
    public async Task An_exam_shows_the_marks_of_the_semester_as_a_hint()
    {
        var course = await CourseAsync();
        var student = await StudentAsync(course.Group.Id);
        var current = await CheckAsync(course);
        var module = await CheckAsync(course, AssessmentKind.Module, Day.AddDays(1));
        var missed = await CheckAsync(course, date: Day.AddDays(2));
        await GradeAsync(course.Teacher, current.Id, Mark(student, 4));
        await GradeAsync(course.Teacher, module.Id, Mark(student, 5));
        await GradeAsync(course.Teacher, missed.Id, Absent(student));
        var exam = await ExamAsync(course, Day.AddDays(3));

        var row = Row(await SheetAsync(course.Teacher, exam.Id), student);
        var plain = Row(await SheetAsync(course.Teacher, current.Id), student);

        Assert.Equal([current.Id, module.Id, missed.Id], row.SemesterMarks.Select(m => m.AssessmentId));
        Assert.Equal(4.5, row.SemesterAverage);
        Assert.Null(row.Score);
        Assert.Empty(plain.SemesterMarks);
    }
}
