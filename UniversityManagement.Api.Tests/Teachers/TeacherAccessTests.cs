using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Teachers;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Teachers;

[Collection(nameof(DatabaseCollection))]
public class TeacherAccessTests(TestDatabase database) : TeacherApiTest(database)
{
    [Fact]
    public async Task A_teacher_sees_their_own_card_and_changes_nothing()
    {
        var department = (await GroupAsync()).Specialty.DepartmentId;
        var office = await SignInAsync("AcademicOffice");
        var own = (await CreateTeacherAsync(office, department)).Id;
        var colleague = (await CreateTeacherAsync(office, department)).Id;
        var teacher = await TeacherAsync(own);

        var listed = await ListAsync<TeacherDto>(teacher, "teachers?pageSize=100");
        var card = await GetAsync<TeacherDto>(teacher, $"teachers/{own}");
        HttpResponseMessage[] forbidden =
        [
            await teacher.PostAsJsonAsync("/api/v1/teachers", await RequestAsync(department), Json),
            await teacher.PutAsJsonAsync($"/api/v1/teachers/{own}", await RequestAsync(department), Json),
            await teacher.DeleteAsync($"/api/v1/teachers/{own}")
        ];

        Assert.Equal(own, Assert.Single(listed).Id);
        Assert.NotNull(card.Personal);
        Assert.Equal(new TeacherAccessDto(true, true, false), card.Access);
        Assert.Equal(RecordActionsDto.None, card.Actions);
        Assert.Equal(HttpStatusCode.NotFound, (await teacher.GetAsync($"/api/v1/teachers/{colleague}")).StatusCode);
        Assert.All(forbidden, response => Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode));
    }

    [Fact]
    public async Task A_dean_sees_the_work_card_but_nothing_personal()
    {
        var group = await GroupAsync();
        var office = await SignInAsync("AcademicOffice");
        var id = (await CreateTeacherAsync(office, group.Specialty.DepartmentId)).Id;
        var dean = await SignInAsync("DeanOffice", group.Specialty.Department.FacultyId);

        var card = await GetAsync<TeacherDto>(dean, $"teachers/{id}");

        Assert.Equal("+992 900 11 11 11", card.Phone);
        Assert.Null(card.Personal);
        Assert.Equal(new TeacherAccessDto(false, false, false), card.Access);
        Assert.Equal(HttpStatusCode.Forbidden, (await dean.GetAsync("/api/v1/teacherDocuments")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await dean.DeleteAsync($"/api/v1/teachers/{id}")).StatusCode);
    }

    [Fact]
    public async Task A_faculty_permission_covers_only_its_departments()
    {
        var own = await GroupAsync();
        var other = await GroupAsync();
        var admin = await SignInAsync("Admin");
        var stranger = (await CreateTeacherAsync(admin, other.Specialty.DepartmentId)).Id;
        var user = await TestUsers.CreateAsync(Database);
        await using (var context = Database.CreateContext())
        {
            var permissions = await context.Permissions
                .Where(p => p.Name == "teachers.read" || p.Name == "teachers.manage")
                .ToListAsync();
            context.AddRange(permissions.Select(p => new UserPermission
            {
                UserId = user.Id,
                PermissionId = p.Id,
                Scope = PermissionScope.Faculty,
                FacultyId = own.Specialty.Department.FacultyId
            }));
            await context.SaveChangesAsync();
        }

        var client = await Api.LoginAsync(user.Login);
        var id = (await CreateTeacherAsync(client, own.Specialty.DepartmentId)).Id;
        var outside = await client.PostAsJsonAsync(
            "/api/v1/teachers", await RequestAsync(other.Specialty.DepartmentId), Json);

        Assert.Equal(id, Assert.Single(await ListAsync<TeacherDto>(client, "teachers?pageSize=100")).Id);
        Assert.Equal(HttpStatusCode.Forbidden, outside.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync($"/api/v1/teachers/{stranger}")).StatusCode);
    }

    [Fact]
    public async Task A_student_sees_no_teachers()
    {
        var student = await SignInAsync("Student");

        Assert.Equal(HttpStatusCode.Forbidden, (await student.GetAsync("/api/v1/teachers")).StatusCode);
    }
}
