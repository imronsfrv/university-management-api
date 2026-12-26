using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using university_schedule_api.Controllers.Access;
using university_schedule_api.DTOs.Access;
using university_schedule_api.Extensions;

namespace university_schedule_api.Tests.Infrastructure;

/// <summary>The whole API on a free port, working with the test database.</summary>
public sealed class ApiHost : IAsyncDisposable
{
    private readonly WebApplication _app;

    private ApiHost(WebApplication app)
    {
        _app = app;
        Client = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
    }

    public HttpClient Client { get; }
    public IServiceProvider Services => _app.Services;

    public static async Task<ApiHost> StartAsync(TestDatabase database, TimeProvider? time = null)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Development });
        builder.Configuration.AddInMemoryCollection(TestSettings.Jwt);
        builder.Configuration.AddInMemoryCollection(
            new Dictionary<string, string?> { ["ConnectionStrings:Default"] = database.ConnectionString });
        builder.WebHost.UseUrls("http://127.0.0.1:0");

        builder.Services.AddSerilog(new LoggerConfiguration().CreateLogger());
        builder.Services.AddApi();
        builder.Services.AddFrontendCors(builder.Configuration);
        builder.Services.AddDatabase(builder.Configuration);
        builder.Services.AddAuth(builder.Configuration);
        builder.Services.AddUserManagement();
        builder.Services.AddDictionaries();
        builder.Services.AddStructure();
        builder.Services.AddStudents();
        builder.Services.AddTeachers();
        builder.Services.AddCurricula();
        builder.Services.AddSchedule();
        builder.Services.AddAttendance();
        builder.Services.AddGrading();
        builder.Services.AddReports(builder.Configuration);
        builder.Services.AddInformation();
        builder.Services.AddAuditViewing(builder.Configuration);
        builder.Services.AddControllers().AddApplicationPart(typeof(AuthController).Assembly);
        if (time is not null)
        {
            builder.Services.AddSingleton(time);
        }

        var app = builder.Build();
        app.UseApi();
        await app.StartAsync();

        return new ApiHost(app);
    }

    /// <summary>A separate client that is already logged in.</summary>
    public async Task<HttpClient> LoginAsync(string login, string password = TestUsers.Password)
    {
        var response = await Client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(login, password));
        response.EnsureSuccessStatusCode();
        return ClientFor((await response.Content.ReadFromJsonAsync<TokenResponse>())!.AccessToken);
    }

    public HttpClient ClientFor(string accessToken)
    {
        var client = new HttpClient { BaseAddress = Client.BaseAddress };
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return client;
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await _app.DisposeAsync();
    }
}
