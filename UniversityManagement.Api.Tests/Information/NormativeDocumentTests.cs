using System.Net;
using System.Text;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Information;
using UniversityManagement.Api.Entities.Information;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Information;

[Collection(nameof(DatabaseCollection))]
public class NormativeDocumentTests(TestDatabase database) : ApiTest(database)
{
    private const string Url = "/api/v1/normativeDocuments";

    [Fact]
    public async Task A_document_is_uploaded_downloaded_changed_and_removed()
    {
        var office = await SignInAsync("AcademicOffice");
        var reader = await SignInAsync();
        var title = Unique();
        var content = Encoding.UTF8.GetBytes("%PDF-1.7 test");

        var response = await office.PostAsync(Url, Form(title, "Положение о сессии.pdf", content));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await ResponseAssert.OkAsync<NormativeDocumentDto>(response);
        var listed = Assert.Single(await ListAsync<NormativeDocumentDto>(reader, $"normativeDocuments?search={title}"));
        var file = await reader.GetAsync($"{Url}/{created.Id}/file");

        Assert.Equal(("Положение о сессии.pdf", "application/pdf", content.Length),
            (listed.FileName, listed.ContentType, listed.Size));
        Assert.Equal(content, await file.Content.ReadAsByteArrayAsync());
        Assert.Equal("application/pdf", file.Content.Headers.ContentType!.MediaType);
        Assert.Equal("Положение о сессии.pdf", file.Content.Headers.ContentDisposition!.FileNameStar);

        var renamed = await ResponseAssert.OkAsync<NormativeDocumentDto>(
            await office.PutAsync($"{Url}/{created.Id}", Form(title + " 2")));
        Assert.Equal((title + " 2", content.Length), (renamed.Title, renamed.Size));

        await using (var context = Database.CreateContext())
        {
            var logged = await context.AuditLogEntries.SingleAsync(e =>
                e.EntityName == nameof(NormativeDocument) && e.EntityId == created.Id
                && e.Operation == Enums.AuditOperation.Added);
            Assert.Contains("******", logged.Changes);
            Assert.DoesNotContain(Convert.ToBase64String(content), logged.Changes);
        }

        Assert.Equal(HttpStatusCode.Forbidden, (await reader.DeleteAsync($"{Url}/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await office.DeleteAsync($"{Url}/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await reader.GetAsync($"{Url}/{created.Id}/file")).StatusCode);
    }

    [Fact]
    public async Task Only_allowed_files_of_a_limited_size_are_accepted()
    {
        var office = await SignInAsync("AcademicOffice");

        HttpResponseMessage[] wrong =
        [
            await office.PostAsync(Url, Form("Без файла")),
            await office.PostAsync(Url, Form("Программа", "virus.exe", [1])),
            await office.PostAsync(Url, Form("Переименованная программа", "virus.pdf", "MZ program"u8.ToArray())),
            await office.PostAsync(Url, Form("Переименованный PDF", "document.docx", "%PDF-1.7 test"u8.ToArray())),
            await office.PostAsync(Url, Form("Не текст", "text.txt", [77, 90, 0, 0])),
            await office.PostAsync(Url, Form("Пустой", "empty.pdf", [])),
            await office.PostAsync(Url, Form("Большой", "big.pdf", new byte[10 * 1024 * 1024 + 1]))
        ];

        foreach (var response in wrong)
        {
            await ResponseAssert.ProblemAsync(response, HttpStatusCode.BadRequest, "validation_failed");
        }
    }

    [Theory]
    [InlineData("document.doc", new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 })]
    [InlineData("table.XLSX", new byte[] { 0x50, 0x4B, 0x03, 0x04, 0x14 })]
    [InlineData("picture.jpg", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 })]
    [InlineData("text.txt", new byte[] { 0xD0, 0x9F })]
    [InlineData("utf16.txt", new byte[] { 0xFF, 0xFE, 0x1F, 0x04, 0x20, 0x00 })]
    public async Task A_file_that_is_what_its_extension_says_is_accepted(string name, byte[] content)
    {
        var office = await SignInAsync("AcademicOffice");

        Assert.Equal(HttpStatusCode.Created, (await office.PostAsync(Url, Form(Unique(), name, content))).StatusCode);
    }

    private static MultipartFormDataContent Form(string title, string? fileName = null, byte[]? content = null)
    {
        var form = new MultipartFormDataContent { { new StringContent(title), "Title" } };
        if (fileName is not null)
        {
            form.Add(new ByteArrayContent(content!), "File", fileName);
        }

        return form;
    }
}
