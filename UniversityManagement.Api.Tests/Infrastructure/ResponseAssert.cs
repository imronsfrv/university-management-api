using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace UniversityManagement.Api.Tests.Infrastructure;

public static class ResponseAssert
{
    public static async Task ProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(code, body.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("detail").GetString()));
    }

    public static async Task<T> OkAsync<T>(HttpResponseMessage response, JsonSerializerOptions? options = null)
    {
        Assert.True(response.IsSuccessStatusCode,
            $"{(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
        return (await response.Content.ReadFromJsonAsync<T>(options))!;
    }
}
