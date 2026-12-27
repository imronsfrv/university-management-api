using System.Net;
using System.Net.Http.Json;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Students;

[Collection(nameof(DatabaseCollection))]
public class StudentAccessTests(TestDatabase database) : StudentApiTest(database)
{
    [Fact]
    public async Task A_teacher_sees_only_the_short_card_of_their_students()
    {
        var group = await GroupAsync();
        var other = await GroupAsync();
        var admin = await SignInAsync("Admin");
        var taught = await RegisterAsync(admin, group.Id);
        var stranger = await RegisterAsync(admin, other.Id);
        await PostAsync<StudentParentDto>(admin, "studentParents",
            new StudentParentRequest(taught.Id, "Раҳимова", "Нигина", null, "Мать", null, null, null));
        var teacher = await TeacherAsync(group);

        var listed = await ListAsync<StudentDto>(teacher, "students?pageSize=100");
        var card = await GetAsync<StudentDto>(teacher, $"students/{taught.Id}");

        Assert.Equal(taught.Id, Assert.Single(listed).Id);
        Assert.Equal("+992 900 00 00 00", card.Phone);
        Assert.Null(card.Personal);
        Assert.False(card.Access!.CanReadFullCard);
        Assert.Null(card.Access.HasPhoto);
        Assert.Empty(card.Access.AllowedMovements);
        Assert.Empty(await ListAsync<StudentParentDto>(teacher, "studentParents"));
        Assert.Empty(await ListAsync<StudentMovementDto>(teacher, "studentMovements"));
        Assert.Equal(HttpStatusCode.NotFound, (await teacher.GetAsync($"/api/v1/students/{stranger.Id}")).StatusCode);
        foreach (var closed in new[] { "photo", "sensitive" })
        {
            var response = await teacher.GetAsync($"/api/v1/students/{taught.Id}/{closed}");
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.Forbidden, (await teacher.GetAsync("/api/v1/studentDocuments")).StatusCode);
    }

    [Fact]
    public async Task A_student_reads_their_own_card_and_changes_nothing()
    {
        var group = await GroupAsync();
        var admin = await SignInAsync("Admin");
        var own = await RegisterAsync(admin, group.Id);
        var classmate = await RegisterAsync(admin, group.Id);
        foreach (var id in new[] { own.Id, classmate.Id })
        {
            await PostAsync<StudentParentDto>(admin, "studentParents",
                new StudentParentRequest(id, "Раҳимова", "Нигина", null, "Мать", null, null, null));
        }

        var student = await StudentAsync(own.Id);

        var card = await GetAsync<StudentDto>(student, $"students/{own.Id}");

        Assert.Equal(own.Id, Assert.Single(await ListAsync<StudentDto>(student, "students")).Id);
        Assert.NotNull(card.Personal);
        Assert.Equal(UniversityManagement.Api.DTOs.Common.RecordActionsDto.None, card.Actions);
        Assert.Equal(own.Id, Assert.Single(await ListAsync<StudentParentDto>(student, "studentParents")).StudentId);
        Assert.Single(await ListAsync<StudentMovementDto>(student, "studentMovements"));
        Assert.Equal(HttpStatusCode.NotFound, (await student.GetAsync($"/api/v1/students/{classmate.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await student.DeleteAsync($"/api/v1/students/{own.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await OrderAsync(student, own.Id, StudentMovementType.Expelled, Enrolled)).StatusCode);
    }

    [Fact]
    public async Task Students_are_closed_to_the_others()
    {
        var office = await SignInAsync("AcademicOffice");
        var nobody = await SignInAsync();

        Assert.Equal(HttpStatusCode.Forbidden, (await office.GetAsync("/api/v1/students")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await nobody.GetAsync("/api/v1/students")).StatusCode);
    }

    [Fact]
    public async Task Sensitive_data_has_its_own_permissions_and_is_not_part_of_the_card()
    {
        var group = await GroupAsync();
        var dean = await DeanAsync(group);
        var id = (await RegisterAsync(dean, group.Id)).Id;

        var saved = await ResponseAssert.OkAsync<StudentSensitiveDto>(
            await dean.PutAsJsonAsync($"/api/v1/students/{id}/sensitive", new StudentSensitiveDto(true, false), Json),
            Json);
        var request = Registration(group.Id);
        (await dean.PutAsJsonAsync($"/api/v1/students/{id}", (StudentRequest)request, Json)).EnsureSuccessStatusCode();

        Assert.Equal(new StudentSensitiveDto(true, false), saved);
        Assert.Equal(saved, await GetAsync<StudentSensitiveDto>(dean, $"students/{id}/sensitive"));
        Assert.DoesNotContain("isOrphan", await dean.GetStringAsync($"/api/v1/students/{id}"));
    }
}
