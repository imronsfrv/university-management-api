using System.Net;
using System.Text;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Students;

[Collection(nameof(DatabaseCollection))]
public class StudentFilesTests(TestDatabase database) : StudentApiTest(database)
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3];
    private static readonly byte[] Pdf = Encoding.UTF8.GetBytes("%PDF-1.7 test");

    [Fact]
    public async Task A_photo_is_uploaded_read_and_removed()
    {
        var group = await GroupAsync();
        var dean = await DeanAsync(group);
        var id = (await RegisterAsync(dean, group.Id)).Id;
        var url = $"/api/v1/students/{id}/photo";

        var saved = await dean.PutAsync(url, Form("face.png", Png));
        var photo = await dean.GetAsync(url);
        var card = await GetAsync<StudentDto>(dean, $"students/{id}");

        Assert.Equal(HttpStatusCode.NoContent, saved.StatusCode);
        Assert.Equal(Png, await photo.Content.ReadAsByteArrayAsync());
        Assert.Equal("image/png", photo.Content.Headers.ContentType!.MediaType);
        Assert.True(card.Access!.HasPhoto);

        await using (var context = Database.CreateContext())
        {
            var logged = await context.AuditLogEntries
                .Where(e => e.EntityName == nameof(Student) && e.EntityId == id)
                .OrderByDescending(e => e.Id)
                .FirstAsync();
            Assert.Contains("******", logged.Changes);
            Assert.DoesNotContain(Convert.ToBase64String(Png), logged.Changes);
        }

        Assert.Equal(HttpStatusCode.NoContent, (await dean.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await dean.GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task Only_a_small_picture_is_accepted_as_a_photo()
    {
        var group = await GroupAsync();
        var dean = await DeanAsync(group);
        var url = $"/api/v1/students/{(await RegisterAsync(dean, group.Id)).Id}/photo";
        var large = new byte[2 * 1024 * 1024 + 1];
        Png.CopyTo(large, 0);

        HttpResponseMessage[] wrong =
        [
            await dean.PutAsync(url, Form("face.png", Pdf)),
            await dean.PutAsync(url, Form("face.png", [])),
            await dean.PutAsync(url, Form("face.png", large))
        ];

        foreach (var response in wrong)
        {
            await ResponseAssert.ProblemAsync(response, HttpStatusCode.BadRequest, "validation_failed");
        }
    }

    [Fact]
    public async Task A_document_keeps_one_scan()
    {
        var group = await GroupAsync();
        var dean = await DeanAsync(group);
        var id = (await RegisterAsync(dean, group.Id)).Id;
        const string url = "/api/v1/studentDocuments";

        var response = await dean.PostAsync(url, Document(id, "Паспорт", "Паспорт.pdf", Pdf));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await ResponseAssert.OkAsync<StudentDocumentDto>(response, Json);
        var file = await dean.GetAsync($"{url}/{created.Id}/file");
        var renamed = await ResponseAssert.OkAsync<StudentDocumentDto>(
            await dean.PutAsync($"{url}/{created.Id}", Document(id, "Загранпаспорт")), Json);

        Assert.Equal(("Паспорт.pdf", "application/pdf", Pdf.Length),
            (created.FileName, created.ContentType, created.Size!.Value));
        Assert.Equal(Pdf, await file.Content.ReadAsByteArrayAsync());
        Assert.Equal(("Загранпаспорт", "Паспорт.pdf"), (renamed.DocumentType, renamed.FileName));
        await ResponseAssert.ProblemAsync(
            await dean.PostAsync(url, Document(id, "Аттестат", "virus.pdf", [1, 2, 3])),
            HttpStatusCode.BadRequest, "validation_failed");

        Assert.Equal(HttpStatusCode.NoContent, (await dean.DeleteAsync($"{url}/{created.Id}/file")).StatusCode);
        Assert.Null((await GetAsync<StudentDocumentDto>(dean, $"studentDocuments/{created.Id}")).FileName);
        Assert.Equal(HttpStatusCode.NotFound, (await dean.GetAsync($"{url}/{created.Id}/file")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await dean.DeleteAsync($"{url}/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task A_dean_of_another_faculty_reaches_no_files()
    {
        var group = await GroupAsync();
        var dean = await DeanAsync(group);
        var stranger = await DeanAsync(await GroupAsync());
        var id = (await RegisterAsync(dean, group.Id)).Id;
        (await dean.PutAsync($"/api/v1/students/{id}/photo", Form("face.png", Png))).EnsureSuccessStatusCode();
        var document = await ResponseAssert.OkAsync<StudentDocumentDto>(
            await dean.PostAsync("/api/v1/studentDocuments", Document(id, "Паспорт", "p.pdf", Pdf)), Json);

        HttpResponseMessage[] closed =
        [
            await stranger.GetAsync($"/api/v1/students/{id}/photo"),
            await stranger.PutAsync($"/api/v1/students/{id}/photo", Form("face.png", Png)),
            await stranger.GetAsync($"/api/v1/students/{id}/sensitive"),
            await stranger.GetAsync($"/api/v1/studentDocuments/{document.Id}"),
            await stranger.GetAsync($"/api/v1/studentDocuments/{document.Id}/file"),
            await stranger.PostAsync("/api/v1/studentDocuments", Document(id, "Чужой")),
            await stranger.DeleteAsync($"/api/v1/studentDocuments/{document.Id}")
        ];

        Assert.All(closed, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
    }

    private static MultipartFormDataContent Form(string fileName, byte[] content) =>
        new() { { new ByteArrayContent(content), "File", fileName } };

    private static MultipartFormDataContent Document(
        int studentId, string type, string? fileName = null, byte[]? content = null)
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent(studentId.ToString()), "StudentId" },
            { new StringContent(type), "DocumentType" }
        };
        if (fileName is not null)
        {
            form.Add(new ByteArrayContent(content!), "File", fileName);
        }

        return form;
    }
}
