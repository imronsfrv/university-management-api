using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Teachers;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Teachers;

/// <summary>What the teacher tests share: requests and accounts.</summary>
public abstract class TeacherApiTest(TestDatabase database) : ApiTest(database)
{
    protected Task<Group> GroupAsync() => TestStructure.CreateGroupAsync(Database);

    protected async Task<int> PositionAsync(string name = "Доцент")
    {
        await using var context = Database.CreateContext();
        return await context.Positions.Where(p => p.Name == name).Select(p => p.Id).SingleAsync();
    }

    protected async Task<TeacherRequest> RequestAsync(int departmentId) => new()
    {
        LastName = Unique(),
        FirstName = "Мадина",
        BirthDate = new DateOnly(1985, 5, 20),
        Gender = Gender.Female,
        Phone = "+992 900 11 11 11",
        Address = "Душанбе, улица Айни, 2",
        DepartmentId = departmentId,
        PositionId = await PositionAsync(),
        Rate = 0.5m,
        Specialization = "Базы данных"
    };

    protected async Task<TeacherDto> CreateTeacherAsync(HttpClient client, int departmentId) =>
        await PostAsync<TeacherDto>(client, "teachers", await RequestAsync(departmentId));

    /// <summary>The account of the teacher.</summary>
    protected async Task<HttpClient> TeacherAsync(int teacherId)
    {
        var user = await TestUsers.CreateAsync(Database, "Teacher");
        await using (var context = Database.CreateContext())
        {
            (await context.Users.SingleAsync(u => u.Id == user.Id)).TeacherId = teacherId;
            await context.SaveChangesAsync();
        }

        return await Api.LoginAsync(user.Login);
    }
}
