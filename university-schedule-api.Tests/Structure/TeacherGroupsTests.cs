using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Structure;
using university_schedule_api.Entities.Access;
using university_schedule_api.Entities.Curricula;
using university_schedule_api.Entities.Teachers;
using university_schedule_api.Enums;
using university_schedule_api.Tests.Infrastructure;

namespace university_schedule_api.Tests.Structure;

[Collection(nameof(DatabaseCollection))]
public class TeacherGroupsTests(TestDatabase database) : ApiTest(database)
{
    [Fact]
    public async Task A_teacher_sees_only_the_groups_they_teach()
    {
        var taught = await TestStructure.CreateGroupAsync(Database);
        await TestStructure.CreateGroupAsync(Database);
        var user = await TestUsers.CreateAsync(Database, "Teacher");
        await using (var context = Database.CreateContext())
        {
            var teacher = new Teacher
            {
                LastName = Unique(), FirstName = "Тест", DepartmentId = taught.Specialty.DepartmentId
            };
            var year = new AcademicYear
            {
                Name = Unique(), StartDate = new DateOnly(1990, 9, 1), EndDate = new DateOnly(1991, 6, 30)
            };
            context.Add(new TeachingAssignment
            {
                GroupId = taught.Id,
                Teacher = teacher,
                Subject = new Subject { Name = Unique() },
                PlanSemester = 1,
                Semester = new Semester
                {
                    AcademicYear = year, Number = 1, StartDate = year.StartDate, EndDate = new DateOnly(1990, 12, 30)
                }
            });
            (await context.Users.SingleAsync(u => u.Id == user.Id)).Teacher = teacher;
            await context.SaveChangesAsync();
        }

        var client = await Api.LoginAsync(user.Login);
        var listed = await ListAsync<GroupDto>(client, "groups?pageSize=100");
        var write = await client.DeleteAsync($"/api/v1/groups/{taught.Id}");

        Assert.Equal(taught.Id, Assert.Single(listed).Id);
        Assert.Equal(RecordActionsDto.None, listed[0].Actions);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    [Fact]
    public async Task Only_the_records_the_caller_may_change_are_marked_as_editable()
    {
        var own = await TestStructure.CreateGroupAsync(Database);
        var other = await TestStructure.CreateGroupAsync(Database);
        var user = await TestUsers.CreateAsync(Database, "AcademicOffice");
        await using (var context = Database.CreateContext())
        {
            var deanRole = await context.Roles.Where(r => r.Name == "DeanOffice").Select(r => r.Id).SingleAsync();
            context.Add(new UserRole
            {
                UserId = user.Id, RoleId = deanRole, FacultyId = own.Specialty.Department.FacultyId
            });
            await context.SaveChangesAsync();
        }

        var client = await Api.LoginAsync(user.Login);

        Assert.True((await GetAsync<GroupDto>(client, $"groups/{own.Id}")).Actions.CanEdit);
        Assert.False((await GetAsync<GroupDto>(client, $"groups/{other.Id}")).Actions.CanEdit);
    }
}
