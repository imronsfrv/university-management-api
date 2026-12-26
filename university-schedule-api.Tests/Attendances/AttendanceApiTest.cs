using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.DTOs.Attendances;
using university_schedule_api.DTOs.Curricula;
using university_schedule_api.DTOs.Schedule;
using university_schedule_api.DTOs.Students;
using university_schedule_api.Entities.Structure;
using university_schedule_api.Enums;
using university_schedule_api.Tests.Infrastructure;
using university_schedule_api.Tests.Schedule;

namespace university_schedule_api.Tests.Attendances;

/// <summary>What the attendance tests share: a held lecture and students of its group.</summary>
public abstract class AttendanceApiTest(TestDatabase database) : ScheduleApiTest(database)
{
    protected record Held(
        HttpClient Office,
        Group Group,
        CurriculumItemDto Item,
        TeachingAssignmentDto Assignment,
        LessonDto Lesson,
        HttpClient Teacher);

    /// <summary>A lecture given and recorded on <see cref="ScheduleApiTest.Day"/>.</summary>
    protected async Task<Held> HeldAsync()
    {
        var (office, group, item) = await SubjectAsync();
        var lecture = await LectureAsync(office, group, item);
        var entry = await ScheduleAsync(office, lecture.Id, await ClassroomAsync());
        var teacher = await TeacherAsync(lecture.TeacherId);
        var lesson = await PostAsync<LessonDto>(teacher, "lessons", new LessonRequest(entry.Id));
        return new Held(office, group, item, lecture, lesson, teacher);
    }

    /// <summary>A student enrolled before the pairs of the tests.</summary>
    protected async Task<StudentDto> StudentAsync(int groupId, DateOnly? enrolledOn = null)
    {
        var admin = await SignInAsync("Admin");
        return await PostAsync<StudentDto>(admin, "students", new RegisterStudentRequest
        {
            LastName = Unique(),
            FirstName = "Фаррух",
            BirthDate = new DateOnly(2007, 3, 15),
            Gender = Gender.Male,
            Phone = "+992 900 00 00 00",
            Address = "Душанбе, проспект Рудаки, 1",
            GroupId = groupId,
            OrderNumber = "15-ст",
            Date = enrolledOn ?? new DateOnly(2026, 9, 1)
        });
    }

    protected async Task<HttpClient> AccountOfAsync(int studentId)
    {
        var user = await TestUsers.CreateAsync(Database, "Student");
        await using (var context = Database.CreateContext())
        {
            (await context.Users.SingleAsync(u => u.Id == user.Id)).StudentId = studentId;
            await context.SaveChangesAsync();
        }

        return await Api.LoginAsync(user.Login);
    }

    protected async Task<int> FacultyOfAsync(Group group)
    {
        await using var context = Database.CreateContext();
        return await context.Specialties
            .Where(s => s.Id == group.SpecialtyId)
            .Select(s => s.Department.FacultyId)
            .SingleAsync();
    }

    protected async Task OrderAsync(int studentId, StudentMovementType type, DateOnly date)
    {
        var admin = await SignInAsync("Admin");
        await PostAsync<StudentMovementDto>(admin, "studentMovements", new StudentMovementRequest
        {
            StudentId = studentId,
            Type = type,
            OrderNumber = "20-ст",
            Date = date
        });
    }

    protected static AttendanceMarkRequest Mark(StudentDto student, AttendanceStatus? status, string? reason = null) =>
        new(student.Id, status, reason);

    protected static Task<HttpResponseMessage> TryMarkAsync(
        HttpClient client, int lessonId, params AttendanceMarkRequest[] marks) =>
        client.PutAsJsonAsync($"/api/v1/lessons/{lessonId}/attendance", new AttendanceSheetRequest(marks), Json);

    protected static async Task<AttendanceSheetDto> MarkAsync(
        HttpClient client, int lessonId, params AttendanceMarkRequest[] marks) =>
        await ResponseAssert.OkAsync<AttendanceSheetDto>(await TryMarkAsync(client, lessonId, marks), Json);

    protected static Task<AttendanceSheetDto> SheetAsync(HttpClient client, int lessonId) =>
        GetAsync<AttendanceSheetDto>(client, $"lessons/{lessonId}/attendance");

    protected static Task<IReadOnlyList<AttendanceStatisticsDto>> StatisticsAsync(
        HttpClient client, string by, string query) =>
        ListAsync<AttendanceStatisticsDto>(client, $"attendanceStatistics/{by}?{query}");
}
