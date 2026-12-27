using System.Net;
using System.Net.Http.Json;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Curricula;

[Collection(nameof(DatabaseCollection))]
public class TeachingAssignmentTests(TestDatabase database) : CurriculumApiTest(database)
{
    [Fact]
    public async Task The_calendar_semester_follows_from_the_group_and_the_curriculum()
    {
        var client = await SignInAsync("AcademicOffice");
        var group = await GroupAsync();
        var plan = await PlanAsync(client, group);
        var third = await ItemAsync(client, plan.Id, Hours(lecture: 30), semester: 3);
        var ninth = await ItemAsync(client, plan.Id, Hours(lecture: 30), semester: 9);
        var teacher = await TeacherIdAsync(group);

        var assigned = await AssignAsync(client, third.Id, group.Id, teacher);
        var noYear = await client.PostAsJsonAsync("/api/v1/teachingAssignments",
            new TeachingAssignmentRequest(ninth.Id, group.Id, teacher, LoadType.Lecture), Json);
        var noHours = await client.PostAsJsonAsync("/api/v1/teachingAssignments",
            new TeachingAssignmentRequest(third.Id, group.Id, teacher, LoadType.Lab), Json);
        var otherGroup = await client.PostAsJsonAsync("/api/v1/teachingAssignments",
            new TeachingAssignmentRequest(third.Id, (await GroupAsync()).Id, teacher, LoadType.Lecture), Json);

        var semester = await GetAsync<SemesterDto>(client, $"semesters/{assigned.SemesterId}");
        var renumbered = await client.PutAsJsonAsync($"/api/v1/semesters/{semester.Id}",
            new SemesterRequest(semester.AcademicYearId, 2, semester.StartDate, semester.EndDate));

        await ResponseAssert.ProblemAsync(renumbered, HttpStatusCode.Conflict, "semester_has_assignments");
        Assert.Equal("2027/2028", assigned.AcademicYearName);
        Assert.Equal(1, assigned.SemesterNumber);
        Assert.Equal(30, assigned.Hours);
        await ResponseAssert.ProblemAsync(noYear, HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(noHours, HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(otherGroup, HttpStatusCode.BadRequest, "validation_failed");
    }

    [Fact]
    public async Task One_kind_of_hours_goes_to_the_whole_group_or_to_each_subgroup()
    {
        var client = await SignInAsync("AcademicOffice");
        var group = await GroupAsync();
        var plan = await PlanAsync(client, group);
        var item = await ItemAsync(client, plan.Id, Hours(lecture: 30, lab: 16));
        var teacher = await TeacherIdAsync(group);
        await AssignAsync(client, item.Id, group.Id, teacher, LoadType.Lab, subgroup: 1);
        await AssignAsync(client, item.Id, group.Id, await TeacherIdAsync(group), LoadType.Lab, subgroup: 2);

        var whole = await client.PostAsJsonAsync("/api/v1/teachingAssignments",
            new TeachingAssignmentRequest(item.Id, group.Id, teacher, LoadType.Lab), Json);
        var again = await client.PostAsJsonAsync("/api/v1/teachingAssignments",
            new TeachingAssignmentRequest(item.Id, group.Id, teacher, LoadType.Lab, Subgroup: 2), Json);
        var streamOfLabs = await client.PostAsJsonAsync("/api/v1/teachingAssignments",
            new TeachingAssignmentRequest(item.Id, group.Id, teacher, LoadType.Lab, Stream: 1), Json);

        await ResponseAssert.ProblemAsync(whole, HttpStatusCode.Conflict, "load_already_assigned");
        await ResponseAssert.ProblemAsync(again, HttpStatusCode.Conflict, "load_already_assigned");
        await ResponseAssert.ProblemAsync(streamOfLabs, HttpStatusCode.BadRequest, "validation_failed");
    }

    [Fact]
    public async Task A_stream_has_one_lecturer_and_the_same_hours()
    {
        var client = await SignInAsync("AcademicOffice");
        var group = await GroupAsync();
        var second = await SiblingAsync(group);
        var third = await SiblingAsync(group);
        var plan = await PlanAsync(client, group);
        var item = await ItemAsync(client, plan.Id, Hours(lecture: 30));
        var teacher = await TeacherIdAsync(group);
        var other = await TeacherIdAsync(group);
        var first = await AssignAsync(client, item.Id, group.Id, teacher, stream: 1);
        var next = await AssignAsync(client, item.Id, second.Id, teacher, stream: 1);

        var stranger = await client.PostAsJsonAsync("/api/v1/teachingAssignments",
            new TeachingAssignmentRequest(item.Id, third.Id, other, LoadType.Lecture, Stream: 1), Json);
        var changed = await client.PutAsJsonAsync($"/api/v1/teachingAssignments/{first.Id}",
            new TeachingAssignmentRequest(item.Id, group.Id, other, LoadType.Lecture, Stream: 1), Json);

        await ResponseAssert.ProblemAsync(stranger, HttpStatusCode.BadRequest, "validation_failed");
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(other, (await GetAsync<TeachingAssignmentDto>(client, $"teachingAssignments/{next.Id}")).TeacherId);
    }

    [Fact]
    public async Task Teachers_and_deans_see_their_part_of_the_assignments()
    {
        var office = await SignInAsync("AcademicOffice");
        var group = await GroupAsync();
        var plan = await PlanAsync(office, group);
        var item = await ItemAsync(office, plan.Id, Hours(lecture: 30, practice: 16));
        var teacher = await TeacherIdAsync(group);
        var mine = await AssignAsync(office, item.Id, group.Id, teacher);
        await AssignAsync(office, item.Id, group.Id, await TeacherIdAsync(group), LoadType.Practice);

        var client = await TeacherAsync(teacher);
        var own = await ListAsync<TeachingAssignmentDto>(client, "teachingAssignments?pageSize=100");
        var write = await client.DeleteAsync($"/api/v1/teachingAssignments/{mine.Id}");
        var dean = await SignInAsync("DeanOffice", group.Specialty.Department.FacultyId);
        var faculty = await ListAsync<TeachingAssignmentDto>(dean, "teachingAssignments?pageSize=100");

        Assert.Equal(mine.Id, Assert.Single(own).Id);
        Assert.Equal(RecordActionsDto.None, own[0].Actions);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(2, faculty.Count);
    }
}
