using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Schedule;

/// <summary>A new teacher of an assignment and the pairs that are already scheduled.</summary>
[Collection(nameof(DatabaseCollection))]
public class ScheduleHandoverTests(TestDatabase database) : ScheduleApiTest(database)
{
    /// <summary>A Monday of the seventh semester of the 2026 intake, still ahead.</summary>
    private static readonly DateOnly Ahead = new(2029, 9, 10);

    [Fact]
    public async Task Upcoming_pairs_follow_the_new_teacher_except_the_replaced_ones()
    {
        var (office, group, item) = await UpcomingSubjectAsync();
        var lecture = await LectureAsync(office, group, item);
        var substitute = await TeacherIdAsync(group);
        var newcomer = await TeacherIdAsync(group);
        var room = await ClassroomAsync();
        var own = await ScheduleAsync(office, lecture.Id, room, Ahead);
        var replaced = await PostAsync<ScheduleEntryDto>(
            office, "scheduleEntries", new ScheduleEntryRequest(lecture.Id, Ahead, 2, room, substitute));

        var changed = await GiveAsync(office, lecture, newcomer);

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(newcomer, await TeacherOfAsync(office, own));
        Assert.Equal(substitute, await TeacherOfAsync(office, replaced));
    }

    [Fact]
    public async Task Past_pairs_keep_their_teacher()
    {
        var (office, group, item) = await SubjectAsync();
        var lecture = await LectureAsync(office, group, item);
        var past = await ScheduleAsync(office, lecture.Id, await ClassroomAsync());

        var changed = await GiveAsync(office, lecture, await TeacherIdAsync(group));

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(lecture.TeacherId, await TeacherOfAsync(office, past));
    }

    [Fact]
    public async Task A_teacher_who_is_busy_at_one_of_the_pairs_cannot_take_them_over()
    {
        var (office, group, item) = await UpcomingSubjectAsync();
        var (_, stranger, otherItem) = await UpcomingSubjectAsync();
        var lecture = await LectureAsync(office, group, item);
        var busy = await LectureAsync(office, stranger, otherItem);
        var room = await ClassroomAsync();
        var first = await ScheduleAsync(office, lecture.Id, room, Ahead);
        var second = await ScheduleAsync(office, lecture.Id, room, Ahead.AddDays(7));
        await ScheduleAsync(office, busy.Id, await ClassroomAsync(), Ahead.AddDays(7));

        var refused = await GiveAsync(office, lecture, busy.TeacherId);
        var body = await refused.Content.ReadFromJsonAsync<JsonElement>();
        var kept = await GetAsync<TeachingAssignmentDto>(office, $"teachingAssignments/{lecture.Id}");

        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal("schedule_conflict", body.GetProperty("code").GetString());
        var message = Assert.Single(body.GetProperty("errors").GetProperty("teacherId").EnumerateArray());
        Assert.StartsWith("17.09.2029, пара 1. Преподаватель занят", message.GetString());
        Assert.Equal(lecture.TeacherId, kept.TeacherId);
        Assert.Equal(lecture.TeacherId, await TeacherOfAsync(office, first));
        Assert.Equal(lecture.TeacherId, await TeacherOfAsync(office, second));
    }

    [Fact]
    public async Task The_lectures_of_a_whole_stream_follow_the_new_teacher()
    {
        var (office, group, item) = await UpcomingSubjectAsync();
        var sibling = await SiblingAsync(group);
        var first = await LectureAsync(office, group, item, stream: 1);
        await LectureAsync(office, sibling, item, stream: 1, teacherId: first.TeacherId);
        var newcomer = await TeacherIdAsync(group);
        await ScheduleAsync(office, first.Id, await ClassroomAsync(), Ahead);

        var changed = await GiveAsync(office, first, newcomer);

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(2, (await OfTeacherAsync(office, newcomer)).Count);
        Assert.Empty(await OfTeacherAsync(office, first.TeacherId));
    }

    private async Task<(HttpClient, Entities.Structure.Group, CurriculumItemDto)> UpcomingSubjectAsync()
    {
        await TestCurricula.EnsureYearAsync(Database, 2029);
        return await SubjectAsync(semester: 7);
    }

    private static Task<HttpResponseMessage> GiveAsync(
        HttpClient client, TeachingAssignmentDto assignment, int teacherId) =>
        client.PutAsJsonAsync($"/api/v1/teachingAssignments/{assignment.Id}",
            new TeachingAssignmentRequest(assignment.CurriculumItemId, assignment.GroupId, teacherId,
                LoadType.Lecture, Stream: assignment.Stream),
            Json);

    private static async Task<int> TeacherOfAsync(HttpClient client, ScheduleEntryDto entry) =>
        (await GetAsync<ScheduleEntryDto>(client, $"scheduleEntries/{entry.Id}")).TeacherId;
}
