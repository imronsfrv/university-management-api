using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Services.Access.Users;
using UniversityManagement.Api.Services.TestData.Model;

namespace UniversityManagement.Api.Services.TestData.Sections;

/// <summary>An account for every role; the SuperAdmin is the first administrator.</summary>
public class AccountSection(TestDataSession session, TestUniversity university, string password) : ITestDataSection
{
    private const string Admin = "Admin";
    private const string DeanOffice = "DeanOffice";
    private const string AcademicOffice = "AcademicOffice";
    private const string Teacher = "Teacher";
    private const string Student = "Student";

    /// <param name="Person">The number of the teacher or the student.</param>
    /// <param name="Faculty">The number of the faculty for the dean's office.</param>
    private sealed record Account(string Login, string Name, string[] Roles, int Person = 0, int Faculty = 0);

    private static readonly Account[] Accounts =
    [
        new("admin1", "Администратор1", [Admin]),
        new("dean1", "Деканат1", [DeanOffice], Faculty: 1),
        new("dean2", "Деканат2", [DeanOffice], Faculty: 2),
        new("office1", "УчебныйОтдел1", [AcademicOffice]),
        new("teacher1", "Преподаватель1", [Teacher], Person: 1),
        new("teacher2", "Преподаватель2", [Teacher], Person: 2),
        new("teacher3", "Преподаватель3", [Teacher, DeanOffice], Person: 3, Faculty: 1),
        new("student1", "Студент1", [Student], Person: StudentSection.GoodStudent),
        new("student2", "Студент2", [Student], Person: StudentSection.WeakStudent)
    ];

    public static IReadOnlyList<string> Logins { get; } = Accounts.Select(a => a.Login).ToList();

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        session.Clock.ReturnToNow();
        var roles = await session.RunAsync((AppDbContext db) =>
            db.Roles.ToDictionaryAsync(r => r.Name, r => r.Id, cancellationToken));

        foreach (var account in Accounts)
        {
            var request = new CreateUserRequest(
                account.Login,
                password,
                account.Name,
                account.Roles.Contains(Teacher) ? university.TeacherIds[account.Person - 1] : null,
                account.Roles.Contains(Student) ? university.StudentIds[account.Person - 1] : null,
                account.Roles
                    .Select(role => new RoleAssignment(
                        roles[role], role == DeanOffice ? university.FacultyIds[account.Faculty - 1] : null))
                    .ToList());
            await session.RunAsync((UserCommandService service) => service.CreateAsync(request, cancellationToken));
        }
    }
}
