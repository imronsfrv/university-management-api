using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.DTOs.Access;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Entities.Access;
using university_schedule_api.Entities.Structure;
using university_schedule_api.Enums;
using university_schedule_api.Tests.Infrastructure;

namespace university_schedule_api.Tests.Access;

[Collection(nameof(DatabaseCollection))]
public class UsersTests(TestDatabase database) : IAsyncLifetime
{
    private ApiHost _api = null!;
    private User _admin = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        _api = await ApiHost.StartAsync(database);
        _admin = await TestUsers.CreateAsync(database, "Admin");
        _client = await _api.LoginAsync(_admin.Login);
    }

    public async Task DisposeAsync() => await _api.DisposeAsync();

    [Fact]
    public async Task A_user_is_created_with_roles_and_can_log_in()
    {
        var login = Unique();
        var response = await _client.PostAsJsonAsync("/api/v1/users", new CreateUserRequest(
            login, TestUsers.Password, "Новый", Roles: [new RoleAssignment(await RoleIdAsync("Teacher"))]));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await ResponseAssert.OkAsync<UserDto>(response);
        Assert.Equal("Teacher", Assert.Single(created.Roles).Name);
        Assert.Equal(new UserActionsDto(true, true, true, false, true), created.Actions);
        await _api.LoginAsync(login);
        await ResponseAssert.ProblemAsync(
            await _client.PostAsJsonAsync("/api/v1/users", new CreateUserRequest(login, TestUsers.Password, "Дубль")),
            HttpStatusCode.Conflict, "login_taken");
        await ResponseAssert.ProblemAsync(
            await _client.PostAsJsonAsync("/api/v1/users", new CreateUserRequest("a b", "short", "")),
            HttpStatusCode.BadRequest, "validation_failed");
    }

    [Fact]
    public async Task A_faculty_role_needs_a_faculty_and_others_refuse_one()
    {
        int facultyId;
        await using (var context = database.CreateContext())
        {
            var faculty = new Faculty { Name = Unique() };
            context.Add(faculty);
            await context.SaveChangesAsync();
            facultyId = faculty.Id;
        }

        var user = await TestUsers.CreateAsync(database);
        var dean = await RoleIdAsync("DeanOffice");
        var teacher = await RoleIdAsync("Teacher");

        var without = await SetRolesAsync(_client, user.Id, new RoleAssignment(dean));
        var extra = await SetRolesAsync(_client, user.Id, new RoleAssignment(teacher, facultyId));
        var both = await ResponseAssert.OkAsync<UserDto>(await SetRolesAsync(
            _client, user.Id, new RoleAssignment(dean, facultyId), new RoleAssignment(teacher)));
        var one = await ResponseAssert.OkAsync<UserDto>(
            await SetRolesAsync(_client, user.Id, new RoleAssignment(teacher)));
        var again = await ResponseAssert.OkAsync<UserDto>(
            await SetRolesAsync(_client, user.Id, new RoleAssignment(dean, facultyId)));

        await ResponseAssert.ProblemAsync(without, HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(extra, HttpStatusCode.BadRequest, "validation_failed");
        Assert.Equal(2, both.Roles.Count);
        Assert.Equal("Teacher", Assert.Single(one.Roles).Name);
        Assert.Equal(facultyId, Assert.Single(again.Roles).FacultyId);
        var me = await ResponseAssert.OkAsync<CurrentUserResponse>(
            await (await _api.LoginAsync(user.Login)).GetAsync("/api/v1/auth/me"));
        Assert.Equal([facultyId], me.Permissions.Single(p => p.Name == "students.read").FacultyIds);
    }

    [Fact]
    public async Task Deleting_keeps_the_user_readable_and_ends_the_access()
    {
        var user = await TestUsers.CreateAsync(database, "Teacher");
        var theirs = await _api.LoginAsync(user.Login);

        var deleted = await _client.DeleteAsync($"/api/v1/users/{user.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await theirs.GetAsync("/api/v1/auth/me")).StatusCode);
        Assert.Empty((await ListAsync($"search={user.Login}")).Items);
        var found = Assert.Single((await ListAsync($"search={user.Login}&includeDeleted=true")).Items);
        Assert.True(found.IsDeleted);
        Assert.Empty(found.Roles);
        Assert.False(found.Actions.CanEdit);
        Assert.True((await _client.GetFromJsonAsync<UserDto>($"/api/v1/users/{user.Id}"))!.IsDeleted);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.DeleteAsync($"/api/v1/users/{user.Id}")).StatusCode);
    }

    [Fact]
    public async Task Disabling_and_resetting_the_password_work()
    {
        var user = await TestUsers.CreateAsync(database);

        var reset = await _client.PutAsJsonAsync(
            $"/api/v1/users/{user.Id}/password", new ResetPasswordRequest("Sovsem-novyj-1"));
        await _api.LoginAsync(user.Login, "Sovsem-novyj-1");
        var disabled = await ResponseAssert.OkAsync<UserDto>(await _client.PutAsJsonAsync(
            $"/api/v1/users/{user.Id}", new UpdateUserRequest(user.Login, "Отключён", false, null, null)));
        var login = await _api.Client.PostAsJsonAsync(
            "/api/v1/auth/login", new LoginRequest(user.Login, "Sovsem-novyj-1"));

        Assert.Equal(HttpStatusCode.NoContent, reset.StatusCode);
        Assert.False(disabled.IsActive);
        await ResponseAssert.ProblemAsync(login, HttpStatusCode.Forbidden, "account_disabled");
    }

    [Fact]
    public async Task Nobody_can_delete_disable_or_change_the_roles_of_themselves()
    {
        HttpResponseMessage[] responses =
        [
            await _client.DeleteAsync($"/api/v1/users/{_admin.Id}"),
            await _client.PutAsJsonAsync(
                $"/api/v1/users/{_admin.Id}", new UpdateUserRequest(_admin.Login, "Я", false, null, null)),
            await SetRolesAsync(_client, _admin.Id),
            await _client.PutAsJsonAsync(
                $"/api/v1/users/{_admin.Id}/password", new ResetPasswordRequest("Sovsem-novyj-1"))
        ];

        foreach (var response in responses)
        {
            await ResponseAssert.ProblemAsync(response, HttpStatusCode.Forbidden, "own_account");
        }
    }

    [Fact]
    public async Task A_user_manager_cannot_reach_above_their_own_rights()
    {
        var manager = await TestUsers.CreateAsync(database, await CreateManagerRoleAsync());
        var client = await _api.LoginAsync(manager.Login);
        var ordinary = await TestUsers.CreateAsync(database);

        HttpResponseMessage[] refused =
        [
            await client.PutAsJsonAsync(
                $"/api/v1/users/{_admin.Id}/password", new ResetPasswordRequest("Sovsem-novyj-1")),
            await client.DeleteAsync($"/api/v1/users/{_admin.Id}"),
            await SetRolesAsync(client, ordinary.Id, new RoleAssignment(await RoleIdAsync("Admin"))),
            await client.PostAsJsonAsync("/api/v1/users", new CreateUserRequest(
                Unique(), TestUsers.Password, "Хитрый", Roles: [new RoleAssignment(await RoleIdAsync("Admin"))]))
        ];

        foreach (var response in refused)
        {
            await ResponseAssert.ProblemAsync(response, HttpStatusCode.Forbidden, "higher_rights");
        }

        var seen = await client.GetFromJsonAsync<UserDto>($"/api/v1/users/{_admin.Id}");
        Assert.Equal(new UserActionsDto(false, false, false, false, false), seen!.Actions);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/v1/users/{ordinary.Id}")).StatusCode);
    }

    [Fact]
    public async Task Without_the_permission_the_users_are_closed()
    {
        var teacher = await TestUsers.CreateAsync(database, "Teacher");
        var client = await _api.LoginAsync(teacher.Login);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/v1/users")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/v1/roles")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.DeleteAsync($"/api/v1/users/{_admin.Id}")).StatusCode);
    }

    [Fact]
    public async Task Roles_are_listed_with_their_permissions()
    {
        var roles = await _client.GetFromJsonAsync<PagedResult<RoleDto>>(
            "/api/v1/roles?pageSize=100", Json);

        var dean = roles!.Items.Single(r => r.Name == "DeanOffice");
        Assert.True(dean.RequiresFaculty);
        Assert.Contains(dean.Permissions, p => p is { Name: "students.read", Scope: PermissionScope.Faculty });
    }

    private static readonly System.Text.Json.JsonSerializerOptions Json =
        new(System.Text.Json.JsonSerializerDefaults.Web)
        {
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        };

    private static string Unique() => Guid.NewGuid().ToString("N")[..16];

    private static Task<HttpResponseMessage> SetRolesAsync(HttpClient client, int userId, params RoleAssignment[] roles) =>
        client.PutAsJsonAsync($"/api/v1/users/{userId}/roles", new SetRolesRequest(roles));

    private async Task<PagedResult<UserDto>> ListAsync(string query) =>
        (await _client.GetFromJsonAsync<PagedResult<UserDto>>($"/api/v1/users?{query}"))!;

    private async Task<int> RoleIdAsync(string name)
    {
        await using var context = database.CreateContext();
        return await context.Roles.Where(r => r.Name == name).Select(r => r.Id).SingleAsync();
    }

    /// <summary>A role that manages users and roles but has no other rights.</summary>
    private async Task<string> CreateManagerRoleAsync()
    {
        await using var context = database.CreateContext();
        var role = new Role { Name = Unique(), Title = "Менеджер" };
        var permissions = await context.Permissions
            .Where(p => p.Name == "users.read" || p.Name == "users.manage" || p.Name == "roles.manage")
            .ToListAsync();
        foreach (var permission in permissions)
        {
            role.RolePermissions.Add(new RolePermission { PermissionId = permission.Id, Scope = PermissionScope.All });
        }

        context.Add(role);
        await context.SaveChangesAsync();
        return role.Name;
    }
}
