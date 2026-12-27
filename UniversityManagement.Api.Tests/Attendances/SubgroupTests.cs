using System.Net;
using System.Net.Http.Json;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Attendances;

[Collection(nameof(DatabaseCollection))]
public class SubgroupTests(TestDatabase database) : AttendanceApiTest(database)
{
    private record Split(
        HttpClient Office,
        HttpClient Dean,
        Group Group,
        TeachingAssignmentDto First,
        TeachingAssignmentDto Second,
        StudentDto One,
        StudentDto Two);

    /// <summary>Lab classes of two subgroups and two students of the group, in neither yet.</summary>
    private async Task<Split> SplitAsync()
    {
        var (office, group, item) = await SubjectAsync();
        var first = await LabAsync(office, group, item, 1);
        var second = await LabAsync(office, group, item, 2);
        var dean = await SignInAsync("DeanOffice", await FacultyOfAsync(group));
        return new Split(
            office, dean, group, first, second, await StudentAsync(group.Id), await StudentAsync(group.Id));
    }

    [Fact]
    public async Task The_journal_of_a_subgroup_lists_its_students_or_the_group_while_it_has_none()
    {
        var split = await SplitAsync();
        var first = await HoldAsync(split.Office, split.First);
        var second = await HoldAsync(split.Office, split.Second);

        await SaveAsync(split.Dean, split.First.Id, split.One.Id);
        var listed = await SheetAsync(split.Dean, first);
        var untouched = await SheetAsync(split.Dean, second);
        await SaveAsync(split.Dean, split.Second.Id, split.Two.Id);
        var both = await SheetAsync(split.Dean, second);

        Assert.Equal(split.One.Id, Assert.Single(listed.Students).StudentId);
        Assert.Equal(2, untouched.Students.Count);
        Assert.Equal(split.Two.Id, Assert.Single(both.Students).StudentId);
    }

    [Fact]
    public async Task A_student_is_in_one_subgroup_of_the_classes_and_only_of_their_group()
    {
        var split = await SplitAsync();
        var stranger = await StudentAsync((await SiblingAsync(split.Group)).Id);
        await SaveAsync(split.Dean, split.First.Id, split.One.Id);

        var both = await TrySaveAsync(split.Dean, split.Second.Id, split.One.Id);
        var foreign = await TrySaveAsync(split.Dean, split.First.Id, stranger.Id);
        var seen = await GetAsync<SubgroupListDto>(split.Dean, Url(split.Second.Id));
        var emptied = await SaveAsync(split.Dean, split.First.Id);
        var moved = await SaveAsync(split.Dean, split.Second.Id, split.One.Id);

        await ResponseAssert.ProblemAsync(both, HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(foreign, HttpStatusCode.BadRequest, "validation_failed");
        Assert.Equal((byte)1, seen.Students.Single(s => s.StudentId == split.One.Id).Subgroup);
        Assert.All(emptied.Students, s => Assert.Null(s.Subgroup));
        Assert.Equal((byte)2, moved.Students.Single(s => s.StudentId == split.One.Id).Subgroup);
    }

    [Fact]
    public async Task The_dean_of_the_faculty_splits_the_group_and_others_may_not()
    {
        var split = await SplitAsync();
        var teacher = await TeacherAsync(split.First.TeacherId);
        var foreignDean = await SignInAsync(
            "DeanOffice", await FacultyOfAsync(await TestStructure.CreateGroupAsync(Database)));

        var byTeacher = await TrySaveAsync(teacher, split.First.Id, split.One.Id);
        var byForeignDean = await TrySaveAsync(foreignDean, split.First.Id, split.One.Id);
        var readByTeacher = await GetAsync<SubgroupListDto>(teacher, Url(split.First.Id));
        var otherOfTeacher = await teacher.GetAsync($"/api/v1/{Url(split.Second.Id)}");
        var readByDean = await GetAsync<SubgroupListDto>(split.Dean, Url(split.First.Id));

        Assert.Equal(HttpStatusCode.Forbidden, byTeacher.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, byForeignDean.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherOfTeacher.StatusCode);
        Assert.False(readByTeacher.CanEdit);
        Assert.True(readByDean.CanEdit);
    }

    [Fact]
    public async Task Classes_of_the_whole_group_have_no_list()
    {
        var (office, group, item) = await SubjectAsync();
        var lecture = await LectureAsync(office, group, item);
        var admin = await SignInAsync("Admin");

        var response = await admin.GetAsync($"/api/v1/{Url(lecture.Id)}");

        await ResponseAssert.ProblemAsync(response, HttpStatusCode.Conflict, "no_subgroup");
    }

    [Fact]
    public async Task An_assignment_with_a_list_keeps_its_subgroup_and_takes_the_list_when_removed()
    {
        var split = await SplitAsync();
        await SaveAsync(split.Dean, split.First.Id, split.One.Id);
        var url = $"/api/v1/teachingAssignments/{split.First.Id}";
        var request = new TeachingAssignmentRequest(
            split.First.CurriculumItemId, split.Group.Id, split.First.TeacherId, LoadType.Lab, null, null);

        var changed = await split.Office.PutAsJsonAsync(url, request, Json);
        var removed = await split.Office.DeleteAsync(url);
        var other = await GetAsync<SubgroupListDto>(split.Dean, Url(split.Second.Id));

        await ResponseAssert.ProblemAsync(changed, HttpStatusCode.Conflict, "assignment_in_use");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.All(other.Students, s => Assert.Null(s.Subgroup));
    }

    [Fact]
    public async Task The_group_is_split_in_halves_alphabetically_from_either_subgroup()
    {
        var split = await SplitAsync();
        var third = await StudentAsync(split.Group.Id);
        var alphabetical = new[] { split.One, split.Two, third }
            .OrderBy(s => s.LastName, StringComparer.Ordinal)
            .Select(s => s.Id)
            .ToList();

        var result = await ResponseAssert.OkAsync<SubgroupListDto>(await TrySplitAsync(split.Dean, split.Second.Id), Json);

        Assert.Equal(alphabetical, result.Students.Select(s => s.StudentId));
        Assert.Equal(new byte?[] { 1, 1, 2 }, result.Students.Select(s => s.Subgroup));
    }

    [Fact]
    public async Task Splitting_moves_nobody_and_evens_out_the_rest()
    {
        var split = await SplitAsync();
        var third = await StudentAsync(split.Group.Id);
        var fourth = await StudentAsync(split.Group.Id);
        await SaveAsync(split.Dean, split.Second.Id, split.One.Id, split.Two.Id);

        var result = await ResponseAssert.OkAsync<SubgroupListDto>(await TrySplitAsync(split.Dean, split.First.Id), Json);
        var again = await ResponseAssert.OkAsync<SubgroupListDto>(await TrySplitAsync(split.Dean, split.First.Id), Json);

        var subgroups = result.Students.ToDictionary(s => s.StudentId, s => s.Subgroup);
        Assert.Equal((byte)2, subgroups[split.One.Id]);
        Assert.Equal((byte)2, subgroups[split.Two.Id]);
        Assert.Equal((byte)1, subgroups[third.Id]);
        Assert.Equal((byte)1, subgroups[fourth.Id]);
        Assert.Equal(result.Students, again.Students);
    }

    [Fact]
    public async Task Splitting_needs_both_subgroups_and_the_right_to_manage_the_group()
    {
        var (office, group, item) = await SubjectAsync();
        var only = await LabAsync(office, group, item, 1);
        var admin = await SignInAsync("Admin");
        var teacher = await TeacherAsync(only.TeacherId);

        var alone = await TrySplitAsync(admin, only.Id);
        var byTeacher = await TrySplitAsync(teacher, only.Id);

        await ResponseAssert.ProblemAsync(alone, HttpStatusCode.Conflict, "no_second_subgroup");
        Assert.Equal(HttpStatusCode.Forbidden, byTeacher.StatusCode);
    }

    private static Task<HttpResponseMessage> TrySplitAsync(HttpClient client, int assignmentId) =>
        client.PostAsync($"/api/v1/{Url(assignmentId)}/split", null);

    /// <summary>The held pair of a subgroup; both of them have it in the same slot.</summary>
    private async Task<int> HoldAsync(HttpClient office, TeachingAssignmentDto assignment)
    {
        var entry = await ScheduleAsync(office, assignment.Id, await ClassroomAsync());
        var teacher = await TeacherAsync(assignment.TeacherId);
        return (await PostAsync<LessonDto>(teacher, "lessons", new LessonRequest(entry.Id))).Id;
    }

    private static string Url(int assignmentId) => $"teachingAssignments/{assignmentId}/students";

    private static Task<HttpResponseMessage> TrySaveAsync(
        HttpClient client, int assignmentId, params int[] students) =>
        client.PutAsJsonAsync($"/api/v1/{Url(assignmentId)}", new SubgroupListRequest(students), Json);

    private static async Task<SubgroupListDto> SaveAsync(
        HttpClient client, int assignmentId, params int[] students) =>
        await ResponseAssert.OkAsync<SubgroupListDto>(
            await TrySaveAsync(client, assignmentId, students), Json);
}
