using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Services.Access.Auth;

namespace UniversityManagement.Api.Tests.Infrastructure;

public static class TestUsers
{
    public const string Password = "Parol-12345";

    private static readonly string Hash = new PasswordService().Hash(Password);

    public static async Task<User> CreateAsync(
        TestDatabase database, string? role = null, int? facultyId = null, bool isActive = true)
    {
        await using var context = database.CreateContext();
        var user = new User
        {
            Login = Guid.NewGuid().ToString("N")[..16],
            PasswordHash = Hash,
            DisplayName = "Тест",
            IsActive = isActive
        };
        if (role is not null)
        {
            var roleId = await context.Roles.Where(r => r.Name == role).Select(r => r.Id).SingleAsync();
            user.UserRoles.Add(new UserRole { RoleId = roleId, FacultyId = facultyId });
        }

        context.Add(user);
        await context.SaveChangesAsync();
        return user;
    }
}
