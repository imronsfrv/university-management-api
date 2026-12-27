using System.Net;
using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Attendances;

[Collection(nameof(DatabaseCollection))]
public class AttendanceSheetTests(TestDatabase database) : AttendanceApiTest(database)
{
    [Fact]
    public async Task The_list_has_those_who_studied_in_the_group_on_the_day_of_the_pair()
    {
        var held = await HeldAsync();
        var studying = await StudentAsync(held.Group.Id);
        var onLeave = await StudentAsync(held.Group.Id);
        var onLeaveLater = await StudentAsync(held.Group.Id);
        var expelled = await StudentAsync(held.Group.Id);
        await StudentAsync(held.Group.Id, Day.AddDays(1));
        await OrderAsync(onLeave.Id, StudentMovementType.AcademicLeave, Day);
        await OrderAsync(onLeaveLater.Id, StudentMovementType.AcademicLeave, Day.AddDays(1));
        await OrderAsync(expelled.Id, StudentMovementType.Expelled, Day.AddDays(-1));

        var sheet = await SheetAsync(held.Teacher, held.Lesson.Id);

        Assert.Equal(
            new[] { studying.Id, onLeaveLater.Id }.Order(),
            sheet.Students.Select(s => s.StudentId).Order());
        Assert.All(sheet.Students, s => Assert.Null(s.Status));
        Assert.True(sheet.CanEdit);
    }

    [Fact]
    public async Task Marks_are_saved_changed_and_removed_one_student_at_a_time()
    {
        var held = await HeldAsync();
        var first = await StudentAsync(held.Group.Id);
        var second = await StudentAsync(held.Group.Id);
        await MarkAsync(held.Teacher, held.Lesson.Id,
            Mark(first, AttendanceStatus.Present), Mark(second, AttendanceStatus.Absent));

        var changed = await MarkAsync(held.Teacher, held.Lesson.Id,
            Mark(second, AttendanceStatus.Excused, " Справка 12 "));
        var removed = await MarkAsync(held.Teacher, held.Lesson.Id, Mark(first, null));
        var again = await MarkAsync(held.Teacher, held.Lesson.Id, Mark(first, AttendanceStatus.Late));

        Assert.Equal(AttendanceStatus.Present, Row(changed, first.Id).Status);
        Assert.Equal("Справка 12", Row(changed, second.Id).Reason);
        Assert.Null(Row(removed, first.Id).Status);
        Assert.Equal(AttendanceStatus.Late, Row(again, first.Id).Status);
    }

    [Fact]
    public async Task A_wrong_mark_is_refused()
    {
        var held = await HeldAsync();
        var student = await StudentAsync(held.Group.Id);
        var stranger = await StudentAsync((await SiblingAsync(held.Group)).Id);
        var lessonId = held.Lesson.Id;

        var responses = new[]
        {
            await TryMarkAsync(held.Teacher, lessonId, Mark(stranger, AttendanceStatus.Present)),
            await TryMarkAsync(held.Teacher, lessonId, Mark(student, AttendanceStatus.Excused)),
            await TryMarkAsync(held.Teacher, lessonId, Mark(student, AttendanceStatus.Present, "Болел")),
            await TryMarkAsync(held.Teacher, lessonId, Mark(student, (AttendanceStatus)9)),
            await TryMarkAsync(held.Teacher, lessonId,
                Mark(student, AttendanceStatus.Present), Mark(student, AttendanceStatus.Absent)),
            await TryMarkAsync(held.Teacher, lessonId)
        };

        foreach (var response in responses)
        {
            await ResponseAssert.ProblemAsync(response, HttpStatusCode.BadRequest, "validation_failed");
        }

        Assert.Null(Assert.Single((await SheetAsync(held.Teacher, lessonId)).Students).Status);
    }

    [Fact]
    public async Task A_marked_pair_cannot_be_removed_until_the_marks_are()
    {
        var held = await HeldAsync();
        var student = await StudentAsync(held.Group.Id);
        var url = $"/api/v1/lessons/{held.Lesson.Id}";
        await MarkAsync(held.Teacher, held.Lesson.Id, Mark(student, AttendanceStatus.Present));

        var marked = await GetAsync<LessonDto>(held.Teacher, $"lessons/{held.Lesson.Id}");
        var refused = await held.Teacher.DeleteAsync(url);
        await MarkAsync(held.Teacher, held.Lesson.Id, Mark(student, null));
        var removed = await held.Teacher.DeleteAsync(url);

        Assert.True(marked.HasAttendance);
        Assert.False(marked.Actions.CanDelete);
        await ResponseAssert.ProblemAsync(refused, HttpStatusCode.Conflict, "lesson_has_attendance");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
    }

    private static AttendanceSheetRowDto Row(
        AttendanceSheetDto sheet, int studentId) =>
        sheet.Students.Single(s => s.StudentId == studentId);
}
