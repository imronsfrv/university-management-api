using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Audit;

[Collection(nameof(DatabaseCollection))]
public class AuditViewTests(TestDatabase database) : IAsyncLifetime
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
    public async Task Changes_are_shown_in_the_agreed_format_and_filters_add_up()
    {
        var login = Guid.NewGuid().ToString("N")[..16];
        var created = await ResponseAssert.OkAsync<UserDto>(await _client.PostAsJsonAsync(
            "/api/v1/users", new CreateUserRequest(login, TestUsers.Password, "Новый")));
        await _client.PutAsJsonAsync(
            $"/api/v1/users/{created.Id}", new UpdateUserRequest(login, "Переименован", false, null, null));

        var all = await ItemsAsync($"targetUserId={created.Id}");
        var changes = await ItemsAsync(
            $"userId={_admin.Id}&targetUserId={created.Id}&operationId=2&entityName=User&entityId={created.Id}&periodType=today");
        var nothing = await ItemsAsync($"targetUserId={created.Id}&operationId=3");

        Assert.Equal(2, all.Count);
        Assert.Empty(nothing);
        var item = Assert.Single(changes);
        Assert.Equal(all[0].GetProperty("id").GetInt32(), item.GetProperty("id").GetInt32());
        Assert.Equal(_admin.Id, item.GetProperty("userId").GetInt32());
        Assert.Equal("127.0.0.1", item.GetProperty("ipAddress").GetString());
        Assert.EndsWith("Z", item.GetProperty("dateCreated").GetString());

        var entry = item.GetProperty("logEntries")[0];
        Assert.Equal(2, entry.GetProperty("operationId").GetInt32());
        Assert.Equal("User", entry.GetProperty("entityName").GetString());
        Assert.Equal(created.Id, entry.GetProperty("entityId").GetInt32());
        var active = entry.GetProperty("data").EnumerateArray()
            .Single(d => d.GetProperty("name").GetString() == "isActive");
        Assert.True(active.GetProperty("oldValue").GetBoolean());
        Assert.False(active.GetProperty("newValue").GetBoolean());

        var byId = await _client.GetFromJsonAsync<JsonElement>($"/api/v1/Audit/{item.GetProperty("id")}");
        Assert.Equal(item.GetRawText(), byId.GetRawText());
    }

    [Fact]
    public async Task A_filter_shows_only_the_matching_objects_and_by_id_the_whole_save()
    {
        int teacher;
        await using (var context = database.CreateContext())
        {
            teacher = await context.Roles.Where(r => r.Name == "Teacher").Select(r => r.Id).SingleAsync();
        }

        var created = await ResponseAssert.OkAsync<UserDto>(await _client.PostAsJsonAsync(
            "/api/v1/users", new CreateUserRequest(
                Guid.NewGuid().ToString("N")[..16], TestUsers.Password, "С ролью",
                Roles: [new RoleAssignment(teacher)])));

        var item = Assert.Single(await ItemsAsync($"targetUserId={created.Id}&entityName=UserRole"));
        var whole = await _client.GetFromJsonAsync<JsonElement>($"/api/v1/Audit/{item.GetProperty("id")}");

        Assert.Equal(["UserRole"], Names(item));
        Assert.Equal(["User", "UserRole"], Names(whole).Order(StringComparer.Ordinal));
    }

    private static IEnumerable<string?> Names(JsonElement item) =>
        item.GetProperty("logEntries").EnumerateArray().Select(e => e.GetProperty("entityName").GetString()).ToList();

    [Fact]
    public async Task Dates_limit_the_list()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        Assert.NotEmpty(await ItemsAsync($"userId={_admin.Id}&startDate={today:yyyy-MM-dd}&endDate={today:yyyy-MM-dd}"));
        Assert.Empty(await ItemsAsync($"userId={_admin.Id}&endDate={today.AddDays(-1):yyyy-MM-dd}"));
        Assert.Empty(await ItemsAsync($"userId={_admin.Id}&periodType=lastyear"));
        Assert.Equal(HttpStatusCode.BadRequest, (await _client.GetAsync("/api/v1/Audit?periodType=never")).StatusCode);
    }

    [Fact]
    public async Task Operation_types_have_a_name_key_and_color()
    {
        var all = await _client.GetFromJsonAsync<JsonElement>("/api/v1/Helper/audit-operation-type");
        var one = await _client.GetFromJsonAsync<JsonElement>("/api/v1/Helper/audit-operation-type-by-id/3");
        var missing = await _client.GetAsync("/api/v1/Helper/audit-operation-type-by-id/4");

        Assert.Equal([1, 2, 3], all.EnumerateArray().Select(t => t.GetProperty("key").GetInt32()));
        Assert.Equal("Удаление", one.GetProperty("name").GetString());
        Assert.StartsWith("#", one.GetProperty("color").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task The_log_needs_its_permission()
    {
        var user = await TestUsers.CreateAsync(database, "AcademicOffice");
        var client = await _api.LoginAsync(user.Login);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/v1/Audit")).StatusCode);
        Assert.Equal(
            HttpStatusCode.Forbidden,
            (await client.GetAsync("/api/v1/Helper/audit-operation-type")).StatusCode);
    }

    private async Task<List<JsonElement>> ItemsAsync(string query)
    {
        var page = await _client.GetFromJsonAsync<JsonElement>($"/api/v1/Audit?{query}");
        return page.GetProperty("items").EnumerateArray().ToList();
    }
}
