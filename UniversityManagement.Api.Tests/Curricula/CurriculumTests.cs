using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Curricula;

[Collection(nameof(DatabaseCollection))]
public class CurriculumTests(TestDatabase database) : CurriculumApiTest(database)
{
    [Fact]
    public async Task An_intake_has_one_curriculum_for_each_form_of_study()
    {
        var client = await SignInAsync("AcademicOffice");
        var group = await GroupAsync();
        await PlanAsync(client, group);

        var same = await client.PostAsJsonAsync("/api/v1/curricula", PlanRequest(group), Json);
        var extramural = await client.PostAsJsonAsync(
            "/api/v1/curricula", PlanRequest(group, StudyForm.Extramural), Json);

        await ResponseAssert.ProblemAsync(same, HttpStatusCode.Conflict, "already_exists");
        Assert.Equal(HttpStatusCode.Created, extramural.StatusCode);
    }

    [Fact]
    public async Task A_subject_gets_its_course_and_total_hours_from_the_api()
    {
        var client = await SignInAsync("AcademicOffice");
        var plan = await PlanAsync(client, await GroupAsync());

        var item = await ItemAsync(client, plan.Id, Hours(lecture: 30, lab: 16, selfStudy: 44), semester: 3);
        var secondCourse = await ListAsync<CurriculumItemDto>(client, $"curriculumItems?curriculumId={plan.Id}&course=2");
        var empty = await client.PostAsJsonAsync(
            "/api/v1/curriculumItems", await ItemRequestAsync(client, plan.Id, Hours()), Json);
        var negative = await client.PostAsJsonAsync(
            "/api/v1/curriculumItems", await ItemRequestAsync(client, plan.Id, Hours(lecture: -1, lab: 2)), Json);

        Assert.Equal(2, item.Course);
        Assert.Equal(90, item.TotalHours);
        Assert.Equal(item.Id, Assert.Single(secondCourse).Id);
        await ResponseAssert.ProblemAsync(empty, HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(negative, HttpStatusCode.BadRequest, "validation_failed");
    }

    [Fact]
    public async Task What_teachers_are_assigned_to_cannot_be_moved_or_removed()
    {
        var client = await SignInAsync("Admin");
        var group = await GroupAsync();
        var plan = await PlanAsync(client, group);
        var request = await ItemRequestAsync(client, plan.Id, Hours(lecture: 30, lab: 16));
        var item = await PostAsync<CurriculumItemDto>(client, "curriculumItems", request);
        await AssignAsync(client, item.Id, group.Id, await TeacherIdAsync(group));
        var url = $"/api/v1/curriculumItems/{item.Id}";

        var moved = await client.PutAsJsonAsync(url, request with { Semester = 2 }, Json);
        var withoutLectures = await client.PutAsJsonAsync(url, request with { Hours = Hours(lab: 16) }, Json);
        var moreLectures = await client.PutAsJsonAsync(url, request with { Hours = Hours(lecture: 40) }, Json);
        var deleted = await client.DeleteAsync(url);
        var planDeleted = await client.DeleteAsync($"/api/v1/curricula/{plan.Id}");
        var planMoved = await client.PutAsJsonAsync(
            $"/api/v1/curricula/{plan.Id}", PlanRequest(group, StudyForm.Mixed), Json);
        var groupMoved = await client.PutAsJsonAsync(
            $"/api/v1/groups/{group.Id}",
            new GroupRequest(group.Name, group.SpecialtyId, group.EducationTypeId, StudyForm.Mixed, 1, 2026), Json);

        await ResponseAssert.ProblemAsync(moved, HttpStatusCode.Conflict, "curriculum_item_in_use");
        await ResponseAssert.ProblemAsync(withoutLectures, HttpStatusCode.Conflict, "curriculum_item_in_use");
        Assert.Equal(HttpStatusCode.OK, moreLectures.StatusCode);
        await ResponseAssert.ProblemAsync(deleted, HttpStatusCode.Conflict, "record_in_use");
        await ResponseAssert.ProblemAsync(planDeleted, HttpStatusCode.Conflict, "record_in_use");
        await ResponseAssert.ProblemAsync(planMoved, HttpStatusCode.Conflict, "curriculum_in_use");
        await ResponseAssert.ProblemAsync(groupMoved, HttpStatusCode.Conflict, "group_has_assignments");
    }

    [Fact]
    public async Task A_curriculum_is_deleted_together_with_its_subjects()
    {
        var client = await SignInAsync("AcademicOffice");
        var plan = await PlanAsync(client, await GroupAsync());
        var item = await ItemAsync(client, plan.Id, Hours(lecture: 30));

        var deleted = await client.DeleteAsync($"/api/v1/curricula/{plan.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/v1/curriculumItems/{item.Id}")).StatusCode);
    }

    [Fact]
    public async Task A_student_sees_only_the_curriculum_of_their_group_and_changes_nothing()
    {
        var office = await SignInAsync("Admin");
        var group = await GroupAsync();
        var plan = await PlanAsync(office, group);
        var item = await ItemAsync(office, plan.Id, Hours(lecture: 30));
        var other = await PlanAsync(office, await GroupAsync());
        await ItemAsync(office, other.Id, Hours(lecture: 30));
        var student = await PostAsync<StudentDto>(office, "students", new RegisterStudentRequest
        {
            LastName = Unique(), FirstName = "Фаррух", BirthDate = new DateOnly(2007, 3, 15), Gender = Gender.Male,
            GroupId = group.Id, OrderNumber = "15-ст", Date = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-100)
        });
        var user = await TestUsers.CreateAsync(Database, "Student");
        await using (var context = Database.CreateContext())
        {
            (await context.Users.SingleAsync(u => u.Id == user.Id)).StudentId = student.Id;
            await context.SaveChangesAsync();
        }

        var client = await Api.LoginAsync(user.Login);
        var plans = await ListAsync<CurriculumDto>(client, "curricula?pageSize=100");
        var items = await ListAsync<CurriculumItemDto>(client, "curriculumItems?pageSize=100");
        var foreign = await client.GetAsync($"/api/v1/curricula/{other.Id}");
        var write = await client.DeleteAsync($"/api/v1/curriculumItems/{item.Id}");
        var load = await client.GetAsync("/api/v1/teachingAssignments");

        Assert.Equal(plan.Id, Assert.Single(plans).Id);
        Assert.False(plans[0].Actions.CanEdit);
        Assert.Equal(item.Id, Assert.Single(items).Id);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, load.StatusCode);
    }
}
