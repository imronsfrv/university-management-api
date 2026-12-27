using System.Net;
using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Attendances;

[Collection(nameof(DatabaseCollection))]
public class AttendanceStatisticsTests(TestDatabase database) : AttendanceApiTest(database)
{
    [Fact]
    public async Task Percentages_count_the_present_and_the_late_among_the_marked_pairs()
    {
        var held = await HeldAsync();
        var first = await StudentAsync(held.Group.Id);
        var second = await StudentAsync(held.Group.Id);
        var next = Day.AddDays(7);
        var entry = await ScheduleAsync(held.Office, held.Assignment.Id, await ClassroomAsync(), next);
        var lesson = await PostAsync<LessonDto>(held.Teacher, "lessons", new LessonRequest(entry.Id));
        await MarkAsync(held.Teacher, held.Lesson.Id,
            Mark(first, AttendanceStatus.Present), Mark(second, AttendanceStatus.Excused, "Справка"));
        await MarkAsync(held.Teacher, lesson.Id,
            Mark(first, AttendanceStatus.Absent), Mark(second, AttendanceStatus.Late));
        var query = $"groupId={held.Group.Id}";

        var students = await StatisticsAsync(held.Teacher, "students", query + "&sortBy=percent");
        var group = Assert.Single(await StatisticsAsync(held.Teacher, "groups", query));
        var subject = Assert.Single(await StatisticsAsync(held.Teacher, "subjects", query));
        var later = Assert.Single(await StatisticsAsync(
            held.Teacher, "groups", $"{query}&dateFrom={next:yyyy-MM-dd}"));
        var absences = await ListAsync<AttendanceDto>(held.Teacher, $"attendance?{query}&status=Absent");

        Assert.Equal(2, students.Count);
        Assert.All(students, s => Assert.Equal(50, s.Percent));
        Assert.Equal((1, 1, 1, 1), (group.Present, group.Late, group.Absent, group.Excused));
        Assert.Equal((4, 50d), (group.Total, group.Percent));
        Assert.Equal(held.Item.SubjectId, subject.Id);
        Assert.Equal((2, 50d), (later.Total, later.Percent));
        Assert.Equal(first.Id, Assert.Single(absences).StudentId);
    }

    [Fact]
    public async Task Statistics_cannot_be_sorted_by_an_unknown_field()
    {
        var admin = await SignInAsync("Admin");

        var response = await admin.GetAsync("/api/v1/attendanceStatistics/students?sortBy=reason");

        await ResponseAssert.ProblemAsync(response, HttpStatusCode.BadRequest, "invalid_sort");
    }
}
