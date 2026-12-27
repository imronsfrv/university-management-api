using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Schedule;

[Collection(nameof(DatabaseCollection))]
public class ScheduleTests(TestDatabase database) : ScheduleApiTest(database)
{
    [Fact]
    public async Task A_pair_takes_the_group_lesson_type_and_teacher_from_its_assignment()
    {
        var (office, group, item) = await SubjectAsync();
        var lecture = await LectureAsync(office, group, item);
        var room = await ClassroomAsync();

        var entry = await ScheduleAsync(office, lecture.Id, room);

        Assert.Equal(group.Id, entry.GroupId);
        Assert.Equal(lecture.TeacherId, entry.TeacherId);
        Assert.Equal("Лекция", entry.LessonTypeName);
        Assert.Equal(3, entry.Week);
        Assert.Equal(DayOfWeek.Monday, entry.DayOfWeek);
        Assert.Null(entry.LessonId);
        Assert.Equal(RecordActionsDto.Full, entry.Actions);
    }

    [Fact]
    public async Task The_date_must_be_inside_the_semester_and_the_load_must_be_schedulable()
    {
        var office = await SignInAsync("AcademicOffice");
        var group = await GroupAsync();
        var plan = await PlanAsync(office, group);
        var item = await PostAsync<CurriculumItemDto>(office, "curriculumItems", await ItemRequestAsync(
            office, plan.Id, new CurriculumHours(30, 0, 0, 0, 0, 0, 0, 4, 0, 0)));
        var teacher = await TeacherIdAsync(group);
        var lecture = await AssignAsync(office, item.Id, group.Id, teacher);
        var rating = await AssignAsync(office, item.Id, group.Id, teacher, LoadType.Rating);
        var room = await ClassroomAsync();

        var winter = await TryScheduleAsync(office, lecture.Id, room, new DateOnly(2027, 1, 15));
        var unschedulable = await TryScheduleAsync(office, rating.Id, room);

        await ResponseAssert.ProblemAsync(winter, HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(unschedulable, HttpStatusCode.BadRequest, "validation_failed");
    }

    [Fact]
    public async Task A_classroom_a_teacher_and_a_group_have_one_pair_at_a_time()
    {
        var (office, group, item) = await SubjectAsync();
        var (_, stranger, otherItem) = await SubjectAsync();
        var lecture = await LectureAsync(office, group, item);
        var other = await LectureAsync(office, stranger, otherItem);
        var lab = await LabAsync(office, group, item, subgroup: 1);
        var room = await ClassroomAsync();
        var second = await ClassroomAsync();
        await ScheduleAsync(office, lecture.Id, room);

        var busyRoom = await TryScheduleAsync(office, other.Id, room);
        var busyTeacher = await TryScheduleAsync(office, other.Id, second, teacherId: lecture.TeacherId);
        var busyGroup = await TryScheduleAsync(office, lab.Id, second);
        var nextPair = await TryScheduleAsync(office, other.Id, room, pair: 2);

        Assert.Equal(["classroomId"], await ClashesAsync(busyRoom));
        Assert.Equal(["teacherId"], await ClashesAsync(busyTeacher));
        Assert.Equal(["teachingAssignmentId"], await ClashesAsync(busyGroup));
        Assert.Equal(HttpStatusCode.Created, nextPair.StatusCode);
    }

    [Fact]
    public async Task Subgroups_of_a_group_may_have_pairs_at_the_same_time()
    {
        var (office, group, item) = await SubjectAsync();
        var first = await LabAsync(office, group, item, subgroup: 1);
        var second = await LabAsync(office, group, item, subgroup: 2);
        await ScheduleAsync(office, first.Id, await ClassroomAsync());
        await ScheduleAsync(office, second.Id, await ClassroomAsync());

        var ofFirst = await ListAsync<ScheduleEntryDto>(
            office, $"scheduleEntries?groupId={group.Id}&subgroup=1");

        Assert.Equal((byte)1, Assert.Single(ofFirst).Subgroup);
    }

    [Fact]
    public async Task Two_requests_at_the_same_moment_cannot_take_one_classroom()
    {
        var (office, group, item) = await SubjectAsync();
        var (_, stranger, otherItem) = await SubjectAsync();
        var lecture = await LectureAsync(office, group, item);
        var other = await LectureAsync(office, stranger, otherItem);
        var room = await ClassroomAsync();

        var responses = await Task.WhenAll(
            TryScheduleAsync(office, lecture.Id, room), TryScheduleAsync(office, other.Id, room));

        Assert.Equal(
            [HttpStatusCode.Created, HttpStatusCode.Conflict], responses.Select(r => r.StatusCode).Order());
    }

    [Fact]
    public async Task A_stream_lecture_is_scheduled_moved_and_removed_for_all_its_groups()
    {
        var (office, group, item) = await SubjectAsync();
        var sibling = await SiblingAsync(group);
        var first = await LectureAsync(office, group, item, stream: 1);
        await LectureAsync(office, sibling, item, stream: 1, teacherId: first.TeacherId);
        var room = await ClassroomAsync();
        var second = await ClassroomAsync();

        var entry = await ScheduleAsync(office, first.Id, room);
        var created = await OfTeacherAsync(office, first.TeacherId);

        var moved = await MoveAsync(
            office, entry, new ScheduleEntryRequest(first.Id, Day.AddDays(1), 3, second));
        var after = await OfTeacherAsync(office, first.TeacherId);

        var removed = await office.DeleteAsync($"/api/v1/scheduleEntries/{entry.Id}");

        Assert.Equal(new[] { group.Id, sibling.Id }.Order(), created.Select(e => e.GroupId).Order());
        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);
        Assert.All(after, e => Assert.Equal((Day.AddDays(1), (byte)3, second), (e.Date, e.PairNumber, e.ClassroomId)));
        Assert.Equal(2, after.Count);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Empty(await OfTeacherAsync(office, first.TeacherId));
    }

    [Fact]
    public async Task A_pair_can_be_moved_and_given_to_another_teacher_but_not_to_another_subject()
    {
        var (office, group, item) = await SubjectAsync();
        var lecture = await LectureAsync(office, group, item);
        var lab = await LabAsync(office, group, item, subgroup: 1);
        var substitute = await TeacherIdAsync(group);
        var room = await ClassroomAsync();
        var entry = await ScheduleAsync(office, lecture.Id, room);

        var replaced = await ResponseAssert.OkAsync<ScheduleEntryDto>(
            await MoveAsync(office, entry, new ScheduleEntryRequest(lecture.Id, Day.AddDays(7), 2, room, substitute)),
            Json);
        var otherSubject = await MoveAsync(office, entry, new ScheduleEntryRequest(lab.Id, Day, 1, room));
        var keptReplacement = await ResponseAssert.OkAsync<ScheduleEntryDto>(
            await MoveAsync(office, entry, new ScheduleEntryRequest(lecture.Id, Day.AddDays(7), 3, room)), Json);
        var returned = await ResponseAssert.OkAsync<ScheduleEntryDto>(
            await MoveAsync(office, entry,
                new ScheduleEntryRequest(lecture.Id, Day.AddDays(7), 3, room, lecture.TeacherId)),
            Json);

        Assert.Equal((substitute, 4, (byte)2), (replaced.TeacherId, replaced.Week, replaced.PairNumber));
        Assert.Equal(substitute, keptReplacement.TeacherId);
        Assert.Equal(lecture.TeacherId, returned.TeacherId);
        await ResponseAssert.ProblemAsync(otherSubject, HttpStatusCode.BadRequest, "validation_failed");
    }

    [Fact]
    public async Task The_schedule_is_filtered_by_classroom_day_of_week_and_dates()
    {
        var (office, group, item) = await SubjectAsync();
        var lecture = await LectureAsync(office, group, item);
        var room = await ClassroomAsync();
        var monday = await ScheduleAsync(office, lecture.Id, room, pair: 2);
        var earlier = await ScheduleAsync(office, lecture.Id, room, pair: 1);
        var tuesday = await ScheduleAsync(office, lecture.Id, room, Day.AddDays(1));
        var next = await ScheduleAsync(office, lecture.Id, room, Day.AddDays(7));

        var all = await ListAsync<ScheduleEntryDto>(office, $"scheduleEntries?classroomId={room}");
        var mondays = await ListAsync<ScheduleEntryDto>(
            office, $"scheduleEntries?classroomId={room}&dayOfWeek=Monday");
        var week = await ListAsync<ScheduleEntryDto>(
            office, $"scheduleEntries?classroomId={room}&dateFrom=2026-09-14&dateTo=2026-09-20");

        Assert.Equal([earlier.Id, monday.Id, tuesday.Id, next.Id], all.Select(e => e.Id));
        Assert.Equal([earlier.Id, monday.Id, next.Id], mondays.Select(e => e.Id));
        Assert.Equal([earlier.Id, monday.Id, tuesday.Id], week.Select(e => e.Id));
    }

    [Fact]
    public async Task Students_see_their_group_and_only_the_office_changes_the_schedule()
    {
        var (office, group, item) = await SubjectAsync();
        var (_, stranger, otherItem) = await SubjectAsync();
        var lecture = await LectureAsync(office, group, item);
        var other = await LectureAsync(office, stranger, otherItem);
        var mine = await ScheduleAsync(office, lecture.Id, await ClassroomAsync());
        var foreign = await ScheduleAsync(office, other.Id, await ClassroomAsync());

        var student = await StudentOfAsync(group.Id);
        var teacher = await TeacherAsync(lecture.TeacherId);
        var seen = await ListAsync<ScheduleEntryDto>(student, "scheduleEntries?pageSize=100");
        var hidden = await student.GetAsync($"/api/v1/scheduleEntries/{foreign.Id}");
        var write = await teacher.DeleteAsync($"/api/v1/scheduleEntries/{mine.Id}");

        Assert.Equal(mine.Id, Assert.Single(seen).Id);
        Assert.Equal(RecordActionsDto.None, seen[0].Actions);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    [Fact]
    public async Task A_scheduled_semester_keeps_its_pairs_and_a_lesson_type_of_the_schedule_stays()
    {
        var (office, group, item) = await SubjectAsync();
        var lecture = await LectureAsync(office, group, item);
        var entry = await ScheduleAsync(office, lecture.Id, await ClassroomAsync());
        var admin = await SignInAsync("Admin");
        var semester = await GetAsync<SemesterDto>(admin, $"semesters/{entry.SemesterId}");
        var types = await ListAsync<NamedItemDto>(admin, "lessonTypes?pageSize=100");
        var lectureType = types.Single(t => t.Id == entry.LessonTypeId);

        var shortened = await admin.PutAsJsonAsync($"/api/v1/semesters/{semester.Id}", new SemesterRequest(
            semester.AcademicYearId, semester.Number, semester.StartDate, Day.AddDays(-1)));
        var deleted = await admin.DeleteAsync($"/api/v1/lessonTypes/{lectureType.Id}");

        await ResponseAssert.ProblemAsync(shortened, HttpStatusCode.Conflict, "semester_has_schedule");
        await ResponseAssert.ProblemAsync(deleted, HttpStatusCode.Conflict, "lesson_type_for_schedule");
        Assert.False(lectureType.Actions.CanDelete);
        Assert.True(lectureType.Actions.CanEdit);
    }

    /// <summary>The fields a refused pair blames.</summary>
    private static async Task<string[]> ClashesAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("schedule_conflict", body.GetProperty("code").GetString());
        return body.GetProperty("errors").EnumerateObject().Select(p => p.Name).Order().ToArray();
    }
}
