using System.Net;
using System.Net.Http.Json;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Dictionaries;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Dictionaries;

[Collection(nameof(DatabaseCollection))]
public class DictionaryTests(TestDatabase database) : ApiTest(database)
{
    [Fact]
    public async Task Names_are_trimmed_validated_unique_and_free_again_after_removal()
    {
        var client = await SignInAsync("AcademicOffice");
        var name = Unique();

        var created = await PostAsync<NamedItemDto>(client, "countries", new NamedItemRequest($"  {name} "));
        var duplicate = await client.PostAsJsonAsync("/api/v1/countries", new NamedItemRequest(name));
        var tooLong = await client.PostAsJsonAsync("/api/v1/countries", new NamedItemRequest(new string('a', 101)));
        var renamed = await ResponseAssert.OkAsync<NamedItemDto>(await client.PutAsJsonAsync(
            $"/api/v1/countries/{created.Id}", new NamedItemRequest(name + "2")));
        var deleted = await client.DeleteAsync($"/api/v1/countries/{created.Id}");

        Assert.Equal(name, created.Name);
        Assert.Equal(RecordActionsDto.Full, created.Actions);
        await ResponseAssert.ProblemAsync(duplicate, HttpStatusCode.Conflict, "already_exists");
        await ResponseAssert.ProblemAsync(tooLong, HttpStatusCode.BadRequest, "validation_failed");
        Assert.Equal(name + "2", renamed.Name);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Empty(await ListAsync<NamedItemDto>(client, $"countries?search={name}"));
        await CreateNamedAsync(client, "countries", name + "2");
    }

    [Theory]
    [InlineData("lessonTypes")]
    [InlineData("educationTypes")]
    [InlineData("classroomTypes")]
    [InlineData("controlForms")]
    [InlineData("subjects")]
    [InlineData("countries")]
    [InlineData("nationalities")]
    [InlineData("positions")]
    [InlineData("academicYears")]
    [InlineData("semesters")]
    public async Task Everyone_reads_a_dictionary_and_only_some_change_it(string dictionary)
    {
        var client = await SignInAsync("Student");

        var read = await client.GetAsync($"/api/v1/{dictionary}?sortBy=id");
        var delete = await client.DeleteAsync($"/api/v1/{dictionary}/1");

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
    }

    [Fact]
    public async Task The_fixed_lists_can_only_be_read()
    {
        var client = await SignInAsync("Admin");

        var statuses = await ListAsync<NamedItemDto>(client, "studentStatuses");
        var forms = await GetAsync<List<StudyFormDto>>(client, "helper/study-form");
        var write = await client.PostAsJsonAsync("/api/v1/studentStatuses", new NamedItemRequest(Unique()));

        Assert.Contains(statuses, s => s.Name == "Обучается");
        Assert.Equal([StudyForm.FullTime, StudyForm.Mixed, StudyForm.Extramural], forms.Select(f => f.Key));
        Assert.Equal(HttpStatusCode.MethodNotAllowed, write.StatusCode);
    }

    [Fact]
    public async Task The_kind_of_result_of_a_used_control_form_cannot_change()
    {
        var client = await SignInAsync("AcademicOffice");
        var form = await PostAsync<ControlFormDto>(client, "controlForms", new ControlFormRequest(Unique(), false));
        var group = await TestStructure.CreateGroupAsync(Database);
        await using (var context = Database.CreateContext())
        {
            context.Add(new CurriculumItem
            {
                ControlFormId = form.Id,
                Semester = 1,
                Subject = new Subject { Name = Unique() },
                Curriculum = new Curriculum { Name = "План", SpecialtyId = group.SpecialtyId, AdmissionYear = 2026 }
            });
            await context.SaveChangesAsync();
        }

        var url = $"/api/v1/controlForms/{form.Id}";
        var switched = await client.PutAsJsonAsync(url, new ControlFormRequest(form.Name, true));
        var renamed = await client.PutAsJsonAsync(url, new ControlFormRequest(Unique(), false));

        await ResponseAssert.ProblemAsync(switched, HttpStatusCode.Conflict, "control_form_in_use");
        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
    }
}
