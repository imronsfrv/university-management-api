using System.Net;

namespace UniversityManagement.Api.Tests.Reports;

public static class ReportAssert
{
    /// <summary>The report can be downloaded in every format.</summary>
    /// <param name="address">With the query, if there is any.</param>
    public static async Task FilesAsync(HttpClient client, string address)
    {
        var (path, query) = address.Split('?') is [var p, var q] ? (p, q + "&") : (address, "");
        foreach (var (format, type) in new[]
        {
            ("Xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"),
            ("Csv", "text/csv"),
            ("Pdf", "application/pdf")
        })
        {
            var response = await client.GetAsync($"/api/v1/{path}/export?{query}format={format}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(type, response.Content.Headers.ContentType!.MediaType);
            Assert.EndsWith("." + format.ToLowerInvariant(),
                response.Content.Headers.ContentDisposition!.FileNameStar);
            Assert.NotEmpty(await response.Content.ReadAsByteArrayAsync());
        }
    }

    public static async Task<string> CsvAsync(HttpClient client, string address) =>
        await client.GetStringAsync($"/api/v1/{address}{(address.Contains('?') ? '&' : '?')}format=Csv");
}
