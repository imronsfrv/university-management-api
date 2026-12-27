using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Options.Access;
using UniversityManagement.Api.Services.Access.Auth;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Access;

[Collection(nameof(DatabaseCollection))]
public class AdminBootstrapperTests(TestDatabase database)
{
    [Fact]
    public async Task The_first_administrator_is_created_once_and_only_with_a_good_password()
    {
        await using var api = await ApiHost.StartAsync(database);
        await DisableAdminsAsync();
        var login = "admin-" + Guid.NewGuid().ToString("N")[..10];

        await RunAsync(api, login, "weak");
        Assert.False(await ExistsAsync(login));

        await RunAsync(api, login, TestUsers.Password);
        await RunAsync(api, "second-" + login, TestUsers.Password);

        Assert.True(await ExistsAsync(login));
        Assert.False(await ExistsAsync("second-" + login));
        var client = await api.LoginAsync(login);
        var me = await client.GetFromJsonAsync<CurrentUserResponse>("/api/v1/auth/me");
        Assert.Equal("SuperAdmin", Assert.Single(me!.Roles).Name);
    }

    private static Task RunAsync(ApiHost api, string login, string password) =>
        new AdminBootstrapper(
                api.Services.GetRequiredService<IServiceScopeFactory>(),
                Microsoft.Extensions.Options.Options.Create(new AdminOptions { Login = login, Password = password }),
                NullLogger<AdminBootstrapper>.Instance)
            .EnsureAdminAsync(default);

    private async Task<bool> ExistsAsync(string login)
    {
        await using var context = database.CreateContext();
        return await context.Users.AnyAsync(u => u.Login == login);
    }

    private async Task DisableAdminsAsync()
    {
        await using var context = database.CreateContext();
        var admins = await context.Users
            .Where(u => u.UserRoles.Any(r => r.Role.Name == "SuperAdmin"))
            .ToListAsync();
        admins.ForEach(admin => admin.IsActive = false);
        await context.SaveChangesAsync();
    }
}
