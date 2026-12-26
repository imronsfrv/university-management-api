using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.DTOs.Access;
using university_schedule_api.Tests.Infrastructure;

namespace university_schedule_api.Tests.Access;

[Collection(nameof(DatabaseCollection))]
public class AuthTests(TestDatabase database) : IAsyncLifetime
{
    private readonly TestClock _clock = new();
    private ApiHost _api = null!;

    public async Task InitializeAsync() => _api = await ApiHost.StartAsync(database, _clock);

    public async Task DisposeAsync() => await _api.DisposeAsync();

    [Fact]
    public async Task Wrong_password_and_unknown_login_look_the_same()
    {
        var user = await TestUsers.CreateAsync(database);

        var wrong = await LoginAsync(user.Login, "wrong-password-1");
        var unknown = await LoginAsync("nobody-" + user.Login, TestUsers.Password);

        await ResponseAssert.ProblemAsync(wrong, HttpStatusCode.Unauthorized, "invalid_credentials");
        await ResponseAssert.ProblemAsync(unknown, HttpStatusCode.Unauthorized, "invalid_credentials");
    }

    [Fact]
    public async Task Too_many_wrong_passwords_lock_the_account_for_a_while()
    {
        var user = await TestUsers.CreateAsync(database);
        for (var attempt = 0; attempt < 5; attempt++)
        {
            await LoginAsync(user.Login, "wrong-password-1");
        }

        var locked = await LoginAsync(user.Login, TestUsers.Password);
        _clock.Advance(TimeSpan.FromMinutes(16));
        var later = await LoginAsync(user.Login, TestUsers.Password);

        await ResponseAssert.ProblemAsync(locked, HttpStatusCode.Unauthorized, "invalid_credentials");
        Assert.Equal(HttpStatusCode.OK, later.StatusCode);
    }

    [Fact]
    public async Task Parallel_guesses_cannot_get_past_the_lock()
    {
        var user = await TestUsers.CreateAsync(database);

        await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => LoginAsync(user.Login, "wrong-password-1")));

        await using var context = database.CreateContext();
        var stored = await context.Users.SingleAsync(u => u.Id == user.Id);
        Assert.Equal(5, stored.FailedLoginCount);
        Assert.NotNull(stored.LockedUntil);
    }

    [Fact]
    public async Task A_disabled_account_is_named_only_to_the_one_who_knows_the_password()
    {
        var user = await TestUsers.CreateAsync(database, isActive: false);

        await ResponseAssert.ProblemAsync(
            await LoginAsync(user.Login, TestUsers.Password), HttpStatusCode.Forbidden, "account_disabled");
        await ResponseAssert.ProblemAsync(
            await LoginAsync(user.Login, "wrong-password-1"), HttpStatusCode.Unauthorized, "invalid_credentials");
    }

    [Fact]
    public async Task A_refresh_token_works_once_and_reusing_it_ends_every_session()
    {
        var user = await TestUsers.CreateAsync(database);
        var first = await TokensAsync(user.Login);
        var otherDevice = await TokensAsync(user.Login);

        var second = await ResponseAssert.OkAsync<TokenResponse>(await RefreshAsync(first.RefreshToken));
        var reused = await RefreshAsync(first.RefreshToken);

        await ResponseAssert.ProblemAsync(reused, HttpStatusCode.Unauthorized, "invalid_refresh_token");
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(second.RefreshToken)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(otherDevice.RefreshToken)).StatusCode);
    }

    [Fact]
    public async Task Parallel_refreshes_give_out_only_one_new_pair()
    {
        var user = await TestUsers.CreateAsync(database);
        var tokens = await TokensAsync(user.Login);

        var responses = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => RefreshAsync(tokens.RefreshToken)));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        Assert.Equal(7, responses.Count(r => r.StatusCode == HttpStatusCode.Unauthorized));
    }

    [Fact]
    public async Task Logout_and_expiry_end_a_session_without_touching_the_others()
    {
        var user = await TestUsers.CreateAsync(database);
        var left = await TokensAsync(user.Login);
        var stays = await TokensAsync(user.Login);

        var logout = await _api.Client.PostAsJsonAsync("/api/v1/auth/logout", new RefreshRequest(left.RefreshToken));
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(left.RefreshToken)).StatusCode);
        var next = await ResponseAssert.OkAsync<TokenResponse>(await RefreshAsync(stays.RefreshToken));

        _clock.Advance(TimeSpan.FromDays(8));
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(next.RefreshToken)).StatusCode);
    }

    [Fact]
    public async Task Changing_the_password_ends_the_other_sessions()
    {
        var user = await TestUsers.CreateAsync(database);
        var other = await TokensAsync(user.Login);
        var client = await _api.LoginAsync(user.Login);

        var wrong = await client.PostAsJsonAsync(
            "/api/v1/auth/password", new ChangePasswordRequest("wrong-password-1", "Novyj-12345"));
        var weak = await client.PostAsJsonAsync(
            "/api/v1/auth/password", new ChangePasswordRequest(TestUsers.Password, "short"));
        var changed = await client.PostAsJsonAsync(
            "/api/v1/auth/password", new ChangePasswordRequest(TestUsers.Password, "Novyj-12345"));

        await ResponseAssert.ProblemAsync(wrong, HttpStatusCode.BadRequest, "invalid_current_password");
        await ResponseAssert.ProblemAsync(weak, HttpStatusCode.BadRequest, "validation_failed");
        var tokens = await ResponseAssert.OkAsync<TokenResponse>(changed);
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(other.RefreshToken)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync(user.Login, TestUsers.Password)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await LoginAsync(user.Login, "Novyj-12345")).StatusCode);
        Assert.NotEmpty(tokens.RefreshToken);
    }

    [Fact]
    public async Task Me_returns_the_rights_and_menu_and_disabling_works_at_once()
    {
        var admin = await TestUsers.CreateAsync(database, "Admin");
        var client = await _api.LoginAsync(admin.Login);

        var me = await ResponseAssert.OkAsync<CurrentUserResponse>(await client.GetAsync("/api/v1/auth/me"));
        await using (var context = database.CreateContext())
        {
            (await context.Users.SingleAsync(u => u.Id == admin.Id)).IsActive = false;
            await context.SaveChangesAsync();
        }

        var afterwards = await client.GetAsync("/api/v1/auth/me");

        Assert.Equal("Admin", Assert.Single(me.Roles).Name);
        Assert.Contains(me.Permissions, p => p is { Name: "users.manage", All: true });
        Assert.Equal(["reports", "users", "audit"], me.Menu.Where(m => m.Section.Key == "service").Select(m => m.Key));
        Assert.Contains(me.Menu, m => m is { Key: "groups", Section.Key: "study" });
        await ResponseAssert.ProblemAsync(afterwards, HttpStatusCode.Unauthorized, "not_auth");
    }

    [Fact]
    public async Task The_api_document_marks_the_endpoints_that_need_a_token()
    {
        var document = await _api.Client.GetFromJsonAsync<JsonElement>("/openapi/v1.json");

        var paths = document.GetProperty("paths");
        Assert.True(paths.GetProperty("/api/v1/Auth/me").GetProperty("get").TryGetProperty("security", out var security));
        Assert.True(security[0].TryGetProperty("Bearer", out _));
        Assert.False(paths.GetProperty("/api/v1/Auth/login").GetProperty("post").TryGetProperty("security", out _));
    }

    [Fact]
    public async Task Without_a_token_the_answer_is_401_in_the_common_format()
    {
        var response = await _api.Client.PostAsJsonAsync(
            "/api/v1/auth/password", new ChangePasswordRequest("a", "b"));

        await ResponseAssert.ProblemAsync(response, HttpStatusCode.Unauthorized, "not_auth");
    }

    [Fact]
    public async Task A_login_is_audited_as_done_by_that_user_and_holds_no_secrets()
    {
        var user = await TestUsers.CreateAsync(database);
        var tokens = await TokensAsync(user.Login);

        await using var context = database.CreateContext();
        var log = await context.AuditLogs.Include(l => l.Entries).SingleAsync(l => l.UserId == user.Id);
        var entry = Assert.Single(log.Entries);
        Assert.Equal("RefreshToken", entry.EntityName);
        Assert.Null(entry.TargetUserId);
        Assert.DoesNotContain(tokens.RefreshToken, entry.Changes);
        Assert.Contains("******", entry.Changes);
    }

    private Task<HttpResponseMessage> LoginAsync(string login, string password) =>
        _api.Client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(login, password));

    private Task<HttpResponseMessage> RefreshAsync(string token) =>
        _api.Client.PostAsJsonAsync("/api/v1/auth/refresh", new RefreshRequest(token));

    private async Task<TokenResponse> TokensAsync(string login) =>
        await ResponseAssert.OkAsync<TokenResponse>(await LoginAsync(login, TestUsers.Password));
}
