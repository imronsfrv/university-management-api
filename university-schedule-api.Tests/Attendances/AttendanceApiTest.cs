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
public abstract class AttendanceApiTest(TestDatabase database) : ClassApiTest(database)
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
