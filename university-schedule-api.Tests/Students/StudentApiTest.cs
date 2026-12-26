using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.DTOs.Students;
using university_schedule_api.Entities.Curricula;
using university_schedule_api.Entities.Structure;
using university_schedule_api.Entities.Teachers;
using university_schedule_api.Enums;
using university_schedule_api.Tests.Infrastructure;

namespace university_schedule_api.Tests.Students;

/// <summary>What the student tests share: orders, requests and accounts.</summary>
public abstract class StudentApiTest(TestDatabase database) : ApiTest(database)
{
    protected static readonly DateOnly Enrolled = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-100);

    protected Task<Group> GroupAsync() => TestStructure.CreateGroupAsync(Database);

    protected static int FacultyOf(Group group) => group.Specialty.Department.FacultyId;

    protected Task<HttpClient> DeanAsync(Group group) => SignInAsync("DeanOffice", FacultyOf(group));

    protected static RegisterStudentRequest Registration(int groupId, string? lastName = null) => new()
    {
        LastName = lastName ?? Unique(),
        FirstName = "Фаррух",
        BirthDate = new DateOnly(2007, 3, 15),
        Gender = Gender.Male,
        Phone = "+992 900 00 00 00",
        Address = "Душанбе, проспект Рудаки, 1",
        GroupId = groupId,
        OrderNumber = "15-ст",
        Date = Enrolled
    };

    protected static Task<StudentDto> RegisterAsync(HttpClient client, int groupId, string? lastName = null) =>
        PostAsync<StudentDto>(client, "students", Registration(groupId, lastName));

    protected static Task<HttpResponseMessage> OrderAsync(
        HttpClient client, int studentId, StudentMovementType type, DateOnly date, int? groupId = null) =>
        client.PostAsJsonAsync(
            "/api/v1/studentMovements",
            new StudentMovementRequest
            {
                StudentId = studentId, Type = type, Date = date, GroupId = groupId, OrderNumber = "20-ст"
            },
            Json);

    /// <summary>A teacher who has lessons with the group.</summary>
    protected async Task<HttpClient> TeacherAsync(Group group)
    {
        var user = await TestUsers.CreateAsync(Database, "Teacher");
        await using (var context = Database.CreateContext())
        {
            var teacher = new Teacher
            {
                LastName = Unique(), FirstName = "Тест", DepartmentId = group.Specialty.DepartmentId
            };
            var year = new AcademicYear
            {
                Name = Unique(), StartDate = new DateOnly(1980, 9, 1), EndDate = new DateOnly(1981, 6, 30)
            };
            context.Add(new TeachingAssignment
            {
                GroupId = group.Id,
                Teacher = teacher,
                Subject = new Subject { Name = Unique() },
                PlanSemester = 1,
                Semester = new Semester
                {
                    AcademicYear = year, Number = 1, StartDate = year.StartDate, EndDate = new DateOnly(1980, 12, 30)
                }
            });
            (await context.Users.SingleAsync(u => u.Id == user.Id)).Teacher = teacher;
            await context.SaveChangesAsync();
        }

        return await Api.LoginAsync(user.Login);
    }

    /// <summary>The account of the student.</summary>
    protected async Task<HttpClient> StudentAsync(int studentId)
    {
        var user = await TestUsers.CreateAsync(Database, "Student");
        await using (var context = Database.CreateContext())
        {
            (await context.Users.SingleAsync(u => u.Id == user.Id)).StudentId = studentId;
            await context.SaveChangesAsync();
        }

        return await Api.LoginAsync(user.Login);
    }

    /// <summary>One more group of the same faculty.</summary>
    protected async Task<Group> SiblingAsync(Group group)
    {
        await using var context = Database.CreateContext();
        var sibling = new Group
        {
            Name = Unique(),
            Course = 1,
            AdmissionYear = 2026,
            StudyForm = group.StudyForm,
            EducationTypeId = group.EducationTypeId,
            SpecialtyId = group.SpecialtyId
        };
        context.Add(sibling);
        await context.SaveChangesAsync();

        // The faculty of the sibling is the same one.
        sibling.Specialty = group.Specialty;
        return sibling;
    }
}
