using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Access;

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
        Assert.Equal(new UserActionsDto(true, true, true, false, true, true), created.Actions);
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
        Assert.True((await _client.GetFromJsonAsync<UserDto>($"/api/v1/users/{user.Id}", Json))!.IsDeleted);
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

        var seen = await client.GetFromJsonAsync<UserDto>($"/api/v1/users/{_admin.Id}", Json);
        Assert.Equal(new UserActionsDto(false, false, false, false, false, false), seen!.Actions);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/v1/users/{ordinary.Id}")).StatusCode);
    }

    [Fact]
    public async Task A_super_admin_has_every_right_without_any_listed_for_the_role()
    {
        var super = await TestUsers.CreateAsync(database, "SuperAdmin");
        var theirs = await _api.LoginAsync(super.Login);
        await using var context = database.CreateContext();
        var permissions = await context.Permissions.CountAsync();

        var me = await ResponseAssert.OkAsync<CurrentUserResponse>(await theirs.GetAsync("/api/v1/auth/me"));
        var roles = await theirs.GetFromJsonAsync<PagedResult<RoleDto>>("/api/v1/roles?pageSize=100", Json);
        var audit = await theirs.GetAsync("/api/v1/Audit");

        Assert.False(await context.RolePermissions.AnyAsync(p => p.Role.Name == "SuperAdmin"));
        Assert.Equal(permissions, me.Permissions.Count);
        Assert.All(me.Permissions, p => Assert.True(p.All));
        Assert.Equal(permissions, roles!.Items.Single(r => r.Name == "SuperAdmin").Permissions.Count);
        Assert.Equal(HttpStatusCode.OK, audit.StatusCode);
    }

    [Fact]
    public async Task Only_a_super_admin_manages_a_super_admin_and_gives_the_role()
    {
        var super = await TestUsers.CreateAsync(database, "SuperAdmin");
        var ordinary = await TestUsers.CreateAsync(database);
        var role = new RoleAssignment(await RoleIdAsync("SuperAdmin"));

        HttpResponseMessage[] refused =
        [
            await _client.PutAsJsonAsync(
                $"/api/v1/users/{super.Id}/password", new ResetPasswordRequest("Sovsem-novyj-1")),
            await _client.DeleteAsync($"/api/v1/users/{super.Id}"),
            await SetRolesAsync(_client, ordinary.Id, role)
        ];
        var theirs = await _api.LoginAsync(super.Login);
        var given = await SetRolesAsync(theirs, ordinary.Id, role);

        foreach (var response in refused)
        {
            await ResponseAssert.ProblemAsync(response, HttpStatusCode.Forbidden, "higher_rights");
        }

        await ResponseAssert.OkAsync<UserDto>(given, Json);
        Assert.Equal(HttpStatusCode.NoContent, (await theirs.DeleteAsync($"/api/v1/users/{ordinary.Id}")).StatusCode);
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
    public async Task A_personal_right_adds_to_the_roles_and_can_be_taken_back()
    {
        var user = await TestUsers.CreateAsync(database, "AcademicOffice");
        var theirs = await _api.LoginAsync(user.Login);
        var audit = await PermissionIdAsync("audit.read");
        Assert.Equal(HttpStatusCode.Forbidden, (await theirs.GetAsync("/api/v1/Audit")).StatusCode);

        var given = await ResponseAssert.OkAsync<UserDto>(
            await SetPermissionsAsync(_client, user.Id, new PermissionAssignment(audit, PermissionScope.All)), Json);
        var allowed = await theirs.GetAsync("/api/v1/Audit");
        var me = await ResponseAssert.OkAsync<CurrentUserResponse>(await theirs.GetAsync("/api/v1/auth/me"));
        var taken = await ResponseAssert.OkAsync<UserDto>(await SetPermissionsAsync(_client, user.Id), Json);

        Assert.Equal("audit.read", Assert.Single(given.PersonalPermissions).Name);
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        Assert.Contains(me.Menu, m => m.Key == "audit");
        Assert.Empty(taken.PersonalPermissions);
        Assert.Equal(HttpStatusCode.Forbidden, (await theirs.GetAsync("/api/v1/Audit")).StatusCode);

        await using var context = database.CreateContext();
        Assert.True(await context.AuditLogEntries.AnyAsync(
            e => e.EntityName == "UserPermission" && e.TargetUserId == user.Id));
    }

    [Fact]
    public async Task A_personal_right_is_checked_before_it_is_given()
    {
        var user = await TestUsers.CreateAsync(database);
        var audit = await PermissionIdAsync("audit.read");
        var students = await PermissionIdAsync("students.read");

        HttpResponseMessage[] invalid =
        [
            await SetPermissionsAsync(_client, user.Id, new PermissionAssignment(audit, PermissionScope.Own)),
            await SetPermissionsAsync(_client, user.Id, new PermissionAssignment(students, PermissionScope.Faculty)),
            await SetPermissionsAsync(_client, user.Id, new PermissionAssignment(students, PermissionScope.All, 1)),
            await SetPermissionsAsync(_client, user.Id, new PermissionAssignment(students, (PermissionScope)7))
        ];
        var self = await SetPermissionsAsync(_client, _admin.Id);
        var manager = await TestUsers.CreateAsync(database, await CreateManagerRoleAsync());
        var above = await SetPermissionsAsync(
            await _api.LoginAsync(manager.Login), user.Id, new PermissionAssignment(audit, PermissionScope.All));

        foreach (var response in invalid)
        {
            await ResponseAssert.ProblemAsync(response, HttpStatusCode.BadRequest, "validation_failed");
        }

        await ResponseAssert.ProblemAsync(self, HttpStatusCode.Forbidden, "own_account");
        await ResponseAssert.ProblemAsync(above, HttpStatusCode.Forbidden, "higher_rights");
    }

    [Fact]
    public async Task A_user_with_personal_rights_can_be_deleted()
    {
        var user = await TestUsers.CreateAsync(database);
        await SetPermissionsAsync(
            _client, user.Id, new PermissionAssignment(await PermissionIdAsync("audit.read"), PermissionScope.All));

        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/v1/users/{user.Id}")).StatusCode);
    }

    [Fact]
    public async Task Permissions_are_listed_with_the_scopes_they_allow()
    {
        var page = await _client.GetFromJsonAsync<PagedResult<PermissionDto>>(
            "/api/v1/permissions?pageSize=100", Json);

        Assert.Equal([PermissionScope.All], page!.Items.Single(p => p.Name == "audit.read").AllowedScopes);
        Assert.Equal(3, page.Items.Single(p => p.Name == "students.read").AllowedScopes.Count);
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

    private static Task<HttpResponseMessage> SetPermissionsAsync(
        HttpClient client, int userId, params PermissionAssignment[] permissions) =>
        client.PutAsJsonAsync($"/api/v1/users/{userId}/permissions", new SetPermissionsRequest(permissions));

    private async Task<PagedResult<UserDto>> ListAsync(string query) =>
        (await _client.GetFromJsonAsync<PagedResult<UserDto>>($"/api/v1/users?{query}", Json))!;

    private async Task<int> PermissionIdAsync(string name)
    {
        await using var context = database.CreateContext();
        return await context.Permissions.Where(p => p.Name == name).Select(p => p.Id).SingleAsync();
    }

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
