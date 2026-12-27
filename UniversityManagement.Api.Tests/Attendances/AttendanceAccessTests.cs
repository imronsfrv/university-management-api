using System.Net;
using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Attendances;

[Collection(nameof(DatabaseCollection))]
public class AttendanceAccessTests(TestDatabase database) : AttendanceApiTest(database)
{
    [Fact]
    public async Task A_journal_is_kept_by_the_teacher_of_the_pair_and_the_dean_of_the_faculty()
    {
        var held = await HeldAsync();
        var student = await StudentAsync(held.Group.Id);
        var faculty = await FacultyOfAsync(held.Group);
        var other = await TeacherAsync(await TeacherIdAsync(held.Group));
        var dean = await SignInAsync("DeanOffice", faculty);
        var foreignDean = await SignInAsync(
            "DeanOffice", await FacultyOfAsync(await TestStructure.CreateGroupAsync(Database)));
        var mark = Mark(student, AttendanceStatus.Excused, "Заявление");
        var url = $"/api/v1/lessons/{held.Lesson.Id}/attendance";

        var byOther = await TryMarkAsync(other, held.Lesson.Id, mark);
        var byForeignDean = await TryMarkAsync(foreignDean, held.Lesson.Id, mark);
        var readByOther = await other.GetAsync(url);
        var byOffice = await TryMarkAsync(held.Office, held.Lesson.Id, mark);
        var byDean = await MarkAsync(dean, held.Lesson.Id, mark);
        var seenByForeignDean = await ListAsync<AttendanceDto>(foreignDean, $"attendance?studentId={student.Id}");

        Assert.Equal(HttpStatusCode.NotFound, byOther.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, byForeignDean.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, readByOther.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byOffice.StatusCode);
        Assert.Equal(AttendanceStatus.Excused, Assert.Single(byDean.Students).Status);
        Assert.Empty(seenByForeignDean);
    }

    [Fact]
    public async Task A_student_sees_only_their_own_attendance()
    {
        var held = await HeldAsync();
        var first = await StudentAsync(held.Group.Id);
        var second = await StudentAsync(held.Group.Id);
        await MarkAsync(held.Teacher, held.Lesson.Id,
            Mark(first, AttendanceStatus.Absent), Mark(second, AttendanceStatus.Present));
        var account = await AccountOfAsync(first.Id);
        var query = $"groupId={held.Group.Id}";

        var marks = await ListAsync<AttendanceDto>(account, $"attendance?{query}");
        var students = await StatisticsAsync(account, "students", query);
        var subjects = await StatisticsAsync(account, "subjects", query);
        var groups = await StatisticsAsync(account, "groups", query);
        var journal = await account.GetAsync($"/api/v1/lessons/{held.Lesson.Id}/attendance");
        var change = await TryMarkAsync(account, held.Lesson.Id, Mark(first, AttendanceStatus.Present));

        Assert.Equal(first.Id, Assert.Single(marks).StudentId);
        Assert.Equal(first.Id, Assert.Single(students).Id);
        Assert.Equal(0, Assert.Single(subjects).Percent);
        Assert.Empty(groups);
        Assert.Equal(HttpStatusCode.NotFound, journal.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, change.StatusCode);
    }
}
