using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Schedule;

/// <summary>What the tests of attendance and grades share: students of the group and their orders.</summary>
public abstract class ClassApiTest(TestDatabase database) : ScheduleApiTest(database)
{
    /// <summary>A student enrolled before the pairs of the tests.</summary>
    protected async Task<StudentDto> StudentAsync(int groupId, DateOnly? enrolledOn = null)
    {
        var admin = await SignInAsync("Admin");
        return await PostAsync<StudentDto>(admin, "students", new RegisterStudentRequest
        {
            LastName = Unique(),
            FirstName = "Фаррух",
            BirthDate = new DateOnly(2007, 3, 15),
            Gender = Gender.Male,
            Phone = "+992 900 00 00 00",
            Address = "Душанбе, проспект Рудаки, 1",
            GroupId = groupId,
            OrderNumber = "15-ст",
            Date = enrolledOn ?? new DateOnly(2026, 9, 1)
        });
    }

    protected async Task<HttpClient> AccountOfAsync(int studentId)
    {
        var user = await TestUsers.CreateAsync(Database, "Student");
        await using (var context = Database.CreateContext())
        {
            (await context.Users.SingleAsync(u => u.Id == user.Id)).StudentId = studentId;
            await context.SaveChangesAsync();
        }

        return await Api.LoginAsync(user.Login);
    }

    protected async Task<int> FacultyOfAsync(Group group)
    {
        await using var context = Database.CreateContext();
        return await context.Specialties
            .Where(s => s.Id == group.SpecialtyId)
            .Select(s => s.Department.FacultyId)
            .SingleAsync();
    }

    protected async Task OrderAsync(int studentId, StudentMovementType type, DateOnly date)
    {
        var admin = await SignInAsync("Admin");
        await PostAsync<StudentMovementDto>(admin, "studentMovements", new StudentMovementRequest
        {
            StudentId = studentId,
            Type = type,
            OrderNumber = "20-ст",
            Date = date
        });
    }
}
