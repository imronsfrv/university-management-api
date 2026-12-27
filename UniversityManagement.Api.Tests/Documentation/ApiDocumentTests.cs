using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UniversityManagement.Api.Documentation;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Documentation;

[Collection(nameof(DatabaseCollection))]
public class ApiDocumentTests(TestDatabase database) : ApiTest(database)
{
    [Theory]
    [InlineData("v1", "/api/v1/Bells", "get", "List the bell schedule", "Access: any signed-in user.")]
    [InlineData("v1", "/api/v1/Bells", "post", "Add a pair to the bell schedule",
        "Access: permission `schedule.manage` for the whole university.")]
    [InlineData("v1", "/api/v1/ScheduleEntries/{id}", "delete",
        "Remove a class that has not been held; a stream lecture is removed for all its groups",
        "Access: permission `schedule.manage` for the whole university.")]
    [InlineData("v1-ru", "/api/v1/Lessons", "post", "Отметить пару как проведённую",
        "Доступ: разрешение `lessons.manage`. Если оно выдано на факультет или на свои записи, доступны только они.")]
    public async Task An_endpoint_says_what_it_does_and_who_may_call_it(
        string document, string path, string method, string summary, string access)
    {
        var operation = (await DocumentAsync(document)).GetProperty("paths").GetProperty(path).GetProperty(method);

        Assert.Equal(summary, operation.GetProperty("summary").GetString());
        Assert.Equal(access, operation.GetProperty("description").GetString());
    }

    [Fact]
    public async Task Endpoints_open_to_everyone_say_so()
    {
        var login = (await DocumentAsync("v1")).GetProperty("paths").GetProperty("/api/v1/Auth/login").GetProperty("post");

        Assert.Equal("Access: everyone, without signing in.", login.GetProperty("description").GetString());
    }

    [Fact]
    public void Every_text_belongs_to_an_endpoint_and_is_in_all_languages()
    {
        var actions = Actions();

        foreach (var (action, text) in Texts())
        {
            Assert.Contains(action, actions);
            Assert.Equal(DocumentLanguages.All.Order(), text.GetChildren().Select(l => l.Key).Order());
        }
    }

    [Fact]
    public void Every_endpoint_has_a_text() => Assert.Empty(Actions().Except(Texts().Select(t => t.Action)));

    private HashSet<string> Actions() =>
        Api.Services.GetRequiredService<IActionDescriptorCollectionProvider>().ActionDescriptors.Items
            .OfType<ControllerActionDescriptor>()
            .Select(a => $"{a.ControllerName}.{a.ActionName}")
            .ToHashSet();

    private static IEnumerable<(string Action, IConfigurationSection Text)> Texts() =>
        new ConfigurationBuilder()
            .AddYamlFile(Path.Combine(AppContext.BaseDirectory, "Resources", "endpoints.yaml"))
            .Build()
            .GetSection("endpoints")
            .GetChildren()
            .SelectMany(c => c.GetChildren().Select(a => ($"{c.Key}.{a.Key}", a)));

    private async Task<JsonElement> DocumentAsync(string name) =>
        JsonDocument.Parse(await Api.Client.GetStringAsync($"/openapi/{name}.json")).RootElement;
}
