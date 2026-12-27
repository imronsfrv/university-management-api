using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.Tests.Infrastructure;

/// <summary>A test that talks to the whole API.</summary>
public abstract class ApiTest(TestDatabase database) : IAsyncLifetime
{
    protected static readonly JsonSerializerOptions Json =
        new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    protected TestDatabase Database { get; } = database;
    protected ApiHost Api { get; private set; } = null!;

    public async Task InitializeAsync() => Api = await ApiHost.StartAsync(Database);

    public async Task DisposeAsync() => await Api.DisposeAsync();

    /// <summary>A client of a new user with this role, or without any.</summary>
    protected async Task<HttpClient> SignInAsync(string? role = null, int? facultyId = null) =>
        await Api.LoginAsync((await TestUsers.CreateAsync(Database, role, facultyId)).Login);

    protected static string Unique() => Guid.NewGuid().ToString("N")[..12];

    protected static async Task<T> PostAsync<T>(HttpClient client, string url, object body)
    {
        var response = await client.PostAsJsonAsync($"/api/v1/{url}", body, Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<T>(Json))!;
    }

    protected static async Task<T> GetAsync<T>(HttpClient client, string url) =>
        await ResponseAssert.OkAsync<T>(await client.GetAsync($"/api/v1/{url}"), Json);

    protected static async Task<IReadOnlyList<T>> ListAsync<T>(HttpClient client, string url) =>
        (await GetAsync<PagedResult<T>>(client, url)).Items;

    protected static Task<int> CreateNamedAsync(HttpClient client, string url) =>
        CreateNamedAsync(client, url, Unique());

    protected static async Task<int> CreateNamedAsync(HttpClient client, string url, string name) =>
        (await PostAsync<NamedItemDto>(client, url, new NamedItemRequest(name))).Id;
}
