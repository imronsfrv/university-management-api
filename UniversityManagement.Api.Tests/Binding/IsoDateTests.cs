using System.Net;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Binding;

[Collection(nameof(DatabaseCollection))]
public class IsoDateTests(TestDatabase database) : ApiTest(database)
{
    [Theory]
    [InlineData("2026-12-01", HttpStatusCode.OK)]
    [InlineData("", HttpStatusCode.OK)]
    [InlineData("01.12.2026", HttpStatusCode.BadRequest)]
    [InlineData("12/01/2026", HttpStatusCode.BadRequest)]
    [InlineData("2026-12-32", HttpStatusCode.BadRequest)]
    [InlineData("2026-12-01T00:00:00", HttpStatusCode.BadRequest)]
    public async Task A_date_in_an_address_is_read_only_in_one_format(string date, HttpStatusCode expected)
    {
        var admin = await SignInAsync("Admin");

        var response = await admin.GetAsync($"/api/v1/attendance?dateFrom={date}");

        Assert.Equal(expected, response.StatusCode);
        if (expected == HttpStatusCode.BadRequest)
        {
            await ResponseAssert.ProblemAsync(response, expected, "validation_failed");
        }
    }

    [Fact]
    public async Task A_date_in_a_form_is_read_the_same_way()
    {
        var admin = await SignInAsync("Admin");
        using var form = new MultipartFormDataContent { { new StringContent("01.12.2026"), "IssuedOn" } };

        var response = await admin.PostAsync("/api/v1/studentDocuments", form);

        await ResponseAssert.ProblemAsync(response, HttpStatusCode.BadRequest, "validation_failed");
        Assert.Contains("IssuedOn", await response.Content.ReadAsStringAsync());
    }
}
