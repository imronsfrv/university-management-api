using System.Net;
using System.Net.Http.Json;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Schedule;

[Collection(nameof(DatabaseCollection))]
public class LessonTests(TestDatabase database) : ScheduleApiTest(database)
{
    [Fact]
    public async Task A_teacher_records_only_their_own_pairs_including_replacements()
    {
        var (office, group, item) = await SubjectAsync();
        var lecture = await LectureAsync(office, group, item);
        var substitute = await TeacherIdAsync(group);
        var room = await ClassroomAsync();
        var own = await ScheduleAsync(office, lecture.Id, room);
        var given = await PostAsync<ScheduleEntryDto>(
            office, "scheduleEntries", new ScheduleEntryRequest(lecture.Id, Day, 2, room, substitute));
        var teacher = await TeacherAsync(lecture.TeacherId);
        var replacement = await TeacherAsync(substitute);

        var recorded = await PostAsync<LessonDto>(teacher, "lessons", new LessonRequest(own.Id, "Введение"));
        var foreign = await teacher.PostAsJsonAsync("/api/v1/lessons", new LessonRequest(given.Id), Json);
        var replaced = await PostAsync<LessonDto>(replacement, "lessons", new LessonRequest(given.Id));
        var byOffice = await office.PostAsJsonAsync("/api/v1/lessons", new LessonRequest(own.Id), Json);
        var seen = await ListAsync<LessonDto>(teacher, "lessons?pageSize=100");

        Assert.Equal(substitute, replaced.TeacherId);
        Assert.Equal("Введение", recorded.Topic);
        Assert.Equal(recorded.Id, Assert.Single(seen).Id);
        Assert.Equal(RecordActionsDto.Full, seen[0].Actions);
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byOffice.StatusCode);
    }

    [Fact]
    public async Task A_held_pair_cannot_be_changed_or_recorded_twice()
    {
        var (office, group, item) = await SubjectAsync();
        var lecture = await LectureAsync(office, group, item);
        var room = await ClassroomAsync();
        var entry = await ScheduleAsync(office, lecture.Id, room);
        var admin = await SignInAsync("Admin");
        await PostAsync<LessonDto>(admin, "lessons", new LessonRequest(entry.Id));

        var again = await admin.PostAsJsonAsync("/api/v1/lessons", new LessonRequest(entry.Id), Json);
        var moved = await MoveAsync(office, entry, new ScheduleEntryRequest(lecture.Id, Day, 2, room));
        var removed = await office.DeleteAsync($"/api/v1/scheduleEntries/{entry.Id}");
        var held = await GetAsync<ScheduleEntryDto>(office, $"scheduleEntries/{entry.Id}");

        await ResponseAssert.ProblemAsync(again, HttpStatusCode.Conflict, "already_exists");
        await ResponseAssert.ProblemAsync(moved, HttpStatusCode.Conflict, "lesson_recorded");
        await ResponseAssert.ProblemAsync(removed, HttpStatusCode.Conflict, "lesson_recorded");
        Assert.NotNull(held.LessonId);
        Assert.Equal(RecordActionsDto.None, held.Actions);
    }

    [Fact]
    public async Task A_pair_that_is_still_ahead_cannot_be_recorded()
    {
        await TestCurricula.EnsureYearAsync(Database, 2029);
        var (office, group, item) = await SubjectAsync(semester: 7);
        var lecture = await LectureAsync(office, group, item);
        var entry = await ScheduleAsync(office, lecture.Id, await ClassroomAsync(), new DateOnly(2029, 9, 10));
        var teacher = await TeacherAsync(lecture.TeacherId);

        var early = await teacher.PostAsJsonAsync("/api/v1/lessons", new LessonRequest(entry.Id), Json);

        await ResponseAssert.ProblemAsync(early, HttpStatusCode.BadRequest, "validation_failed");
    }

    [Fact]
    public async Task A_stream_lecture_is_recorded_corrected_and_removed_for_all_its_groups()
    {
        var (office, group, item) = await SubjectAsync();
        var sibling = await SiblingAsync(group);
        var first = await LectureAsync(office, group, item, stream: 1);
        await LectureAsync(office, sibling, item, stream: 1, teacherId: first.TeacherId);
        var entry = await ScheduleAsync(office, first.Id, await ClassroomAsync());
        var teacher = await TeacherAsync(first.TeacherId);
        var url = $"lessons?teacherId={first.TeacherId}";

        var lesson = await PostAsync<LessonDto>(teacher, "lessons", new LessonRequest(entry.Id, "Тема"));
        var corrected = await teacher.PutAsJsonAsync(
            $"/api/v1/lessons/{lesson.Id}", new LessonRequest(entry.Id, "Новая тема"), Json);
        var recorded = await ListAsync<LessonDto>(teacher, url);
        var removed = await teacher.DeleteAsync($"/api/v1/lessons/{lesson.Id}");

        Assert.Equal(HttpStatusCode.OK, corrected.StatusCode);
        Assert.Equal(2, recorded.Count);
        Assert.All(recorded, l => Assert.Equal("Новая тема", l.Topic));
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Empty(await ListAsync<LessonDto>(teacher, url));
    }
}
