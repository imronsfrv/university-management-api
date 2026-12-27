using System.Net;
using System.Text;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Teachers;
using UniversityManagement.Api.Entities.Teachers;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Teachers;

[Collection(nameof(DatabaseCollection))]
public class TeacherFilesTests(TestDatabase database) : TeacherApiTest(database)
{
    private const string Url = "/api/v1/teacherDocuments";
    private static readonly byte[] Pdf = Encoding.UTF8.GetBytes("%PDF-1.7 diploma");

    [Fact]
    public async Task A_document_keeps_one_scan_which_its_teacher_reads()
    {
        var department = (await GroupAsync()).Specialty.DepartmentId;
        var office = await SignInAsync("AcademicOffice");
        var id = (await CreateTeacherAsync(office, department)).Id;
        var teacher = await TeacherAsync(id);
        var colleague = await TeacherAsync((await CreateTeacherAsync(office, department)).Id);

        var created = await ResponseAssert.OkAsync<TeacherDocumentDto>(
            await office.PostAsync(Url, Document(id, "Диплом", "Диплом.pdf", Pdf)), Json);
        var file = await teacher.GetAsync($"{Url}/{created.Id}/file");
        var renamed = await ResponseAssert.OkAsync<TeacherDocumentDto>(
            await office.PutAsync($"{Url}/{created.Id}", Document(id, "Диплом доктора наук")), Json);

        Assert.Equal(("Диплом.pdf", "application/pdf", Pdf.Length),
            (created.FileName, created.ContentType, created.Size!.Value));
        Assert.Equal(Pdf, await file.Content.ReadAsByteArrayAsync());
        Assert.Equal(("Диплом доктора наук", "Диплом.pdf"), (renamed.DocumentType, renamed.FileName));
        Assert.Equal(HttpStatusCode.NotFound, (await colleague.GetAsync($"{Url}/{created.Id}/file")).StatusCode);
        Assert.Empty(await ListAsync<TeacherDocumentDto>(colleague, "teacherDocuments"));
        Assert.Equal(HttpStatusCode.Forbidden, (await teacher.DeleteAsync($"{Url}/{created.Id}")).StatusCode);
        await ResponseAssert.ProblemAsync(
            await office.PostAsync(Url, Document(id, "Приказ", "virus.pdf", [1, 2, 3])),
            HttpStatusCode.BadRequest, "validation_failed");

        await using (var context = Database.CreateContext())
        {
            var logged = await context.AuditLogEntries
                .Where(e => e.EntityName == nameof(TeacherDocument) && e.EntityId == created.Id)
                .OrderBy(e => e.Id)
                .FirstAsync();
            Assert.Contains("******", logged.Changes);
            Assert.DoesNotContain(Convert.ToBase64String(Pdf), logged.Changes);
        }

        Assert.Equal(HttpStatusCode.NoContent, (await office.DeleteAsync($"{Url}/{created.Id}/file")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await office.GetAsync($"{Url}/{created.Id}/file")).StatusCode);
    }

    [Fact]
    public async Task Documents_are_removed_together_with_the_teacher()
    {
        var office = await SignInAsync("AcademicOffice");
        var id = (await CreateTeacherAsync(office, (await GroupAsync()).Specialty.DepartmentId)).Id;
        var document = await ResponseAssert.OkAsync<TeacherDocumentDto>(
            await office.PostAsync(Url, Document(id, "Паспорт")), Json);

        var deleted = await office.DeleteAsync($"/api/v1/teachers/{id}");

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await office.GetAsync($"{Url}/{document.Id}")).StatusCode);
    }

    private static MultipartFormDataContent Document(
        int teacherId, string type, string? fileName = null, byte[]? content = null)
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent(teacherId.ToString()), "TeacherId" },
            { new StringContent(type), "DocumentType" }
        };
        if (fileName is not null)
        {
            form.Add(new ByteArrayContent(content!), "File", fileName);
        }

        return form;
    }
}
