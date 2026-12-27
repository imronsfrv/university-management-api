using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Moq;
using Serilog;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Services.Access.Auth;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Tests.Infrastructure;
using UniversityManagement.Api.Tests.Samples;

namespace UniversityManagement.Api.Tests.Common;

/// <summary>Routes, status codes and response shapes of the base controllers, over real HTTP.</summary>
public class CrudControllerTests : IAsyncLifetime
{
    private const int UserId = 1;

    private readonly Mock<ICrudService<CountryDto, PageRequest, CountryRequest>> _service = new();
    private readonly Mock<IUserAccessProvider> _access = new();
    private WebApplication _app = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Development });
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddSerilog();
        builder.Configuration.AddInMemoryCollection(TestSettings.Jwt);
        builder.Services.AddApi();
        // Never opened: the services behind the controller are mocked.
        builder.Configuration.AddInMemoryCollection(
            new Dictionary<string, string?> { ["ConnectionStrings:Default"] = "Server=unused" });
        builder.Services.AddDatabase(builder.Configuration);
        builder.Services.AddAuth(builder.Configuration);
        builder.Services.AddFrontendCors(builder.Configuration);
        builder.Services.AddControllers().AddApplicationPart(typeof(CountriesController).Assembly);
        builder.Services.AddSingleton(_service.Object);
        builder.Services.AddSingleton(_access.Object);

        _app = builder.Build();
        _app.UseApi();
        await _app.StartAsync();
        _client = new HttpClient { BaseAddress = new Uri(_app.Urls.First()) };

        SignInWith("dictionaries.read", "dictionaries.manage");
        var (tokens, _) = _app.Services.GetRequiredService<ITokenService>().Issue(UserId);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
    }

    private void SignInWith(params string[] permissions) =>
        SignInWith(permissions.Select(p => new PermissionGrant(p, PermissionScope.All)).ToArray());

    private void SignInWith(params PermissionGrant[] grants) =>
        _access.Setup(a => a.FindAsync(UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserAccess(UserId, "tester", "Тест", [], grants));

    [Fact]
    public async Task Without_a_token_or_an_active_user_the_answer_is_401()
    {
        _access.Setup(a => a.FindAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync((UserAccess?)null);
        var disabled = await _client.GetAsync("/api/v1/countries");
        _client.DefaultRequestHeaders.Authorization = null;
        var anonymous = await _client.GetAsync("/api/v1/countries");

        await AssertProblemAsync(disabled, HttpStatusCode.Unauthorized, "not_auth", "Требуется вход в систему");
        await AssertProblemAsync(anonymous, HttpStatusCode.Unauthorized, "not_auth", "Требуется вход в систему");
    }

    [Fact]
    public async Task Reading_and_changing_need_their_own_permissions()
    {
        SignInWith("dictionaries.read");

        var read = await _client.GetAsync("/api/v1/countries/1");
        HttpResponseMessage[] writes =
        [
            await _client.PostAsJsonAsync("/api/v1/countries", new CountryRequest("Тест")),
            await _client.PutAsJsonAsync("/api/v1/countries/1", new CountryRequest("Тест")),
            await _client.DeleteAsync("/api/v1/countries/1")
        ];

        Assert.True(read.IsSuccessStatusCode);
        foreach (var write in writes)
        {
            await AssertProblemAsync(write, HttpStatusCode.Forbidden, "forbidden", "Недостаточно прав");
        }

        _service.Verify(s => s.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task A_limited_permission_does_not_open_a_resource_without_limits()
    {
        SignInWith(new PermissionGrant("dictionaries.read", PermissionScope.Faculty, 1));

        var response = await _client.GetAsync("/api/v1/countries");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _app.DisposeAsync();
    }

    [Fact]
    public async Task List_takes_paging_from_the_query_string()
    {
        _service.Setup(s => s.GetPageAsync(
                It.Is<PageRequest>(r => r.Page == 2 && r.PageSize == 1 && r.SortBy == "name" && r.Descending),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<CountryDto>([new CountryDto(7, "Таджикистан")], 2, 1, 3));

        var body = await _client.GetFromJsonAsync<JsonElement>(
            "/api/v1/countries?page=2&pageSize=1&sortBy=name&descending=true");

        Assert.Equal("Таджикистан", body.GetProperty("items")[0].GetProperty("name").GetString());
        Assert.Equal(3, body.GetProperty("totalPages").GetInt32());
        Assert.True(body.GetProperty("hasNext").GetBoolean());
    }

    [Fact]
    public async Task Create_returns_201_with_the_address_of_the_new_record()
    {
        _service.Setup(s => s.CreateAsync(It.IsAny<CountryRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CountryDto(5, "Тест"));

        var response = await _client.PostAsJsonAsync("/api/v1/countries", new CountryRequest("Тест"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.EndsWith("/api/v1/Countries/5", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Errors_have_one_format_with_a_code_and_a_russian_text()
    {
        _service.Setup(s => s.DeleteAsync(1, It.IsAny<CancellationToken>())).ThrowsAsync(AppException.NotFound());

        var notFound = await _client.DeleteAsync("/api/v1/countries/1");
        var badQuery = await _client.GetAsync("/api/v1/countries?page=abc");

        await AssertProblemAsync(notFound, HttpStatusCode.NotFound, "not_found", "Не найдено");
        await AssertProblemAsync(badQuery, HttpStatusCode.BadRequest, "validation_failed", "Некорректный запрос");
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code, string title)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(code, body.GetProperty("code").GetString());
        Assert.Equal(title, body.GetProperty("title").GetString());
    }
}
