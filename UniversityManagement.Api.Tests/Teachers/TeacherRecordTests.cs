using System.Net;
using System.Net.Http.Json;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Teachers;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Teachers;

[Collection(nameof(DatabaseCollection))]
public class TeacherRecordTests(TestDatabase database) : TeacherApiTest(database)
{
    [Fact]
    public async Task A_teacher_is_registered_changed_found_and_removed()
    {
        var department = (await GroupAsync()).Specialty.DepartmentId;
        var office = await SignInAsync("AcademicOffice");

        var created = await CreateTeacherAsync(office, department);
        var request = await RequestAsync(department);
        request.PositionId = await PositionAsync("Профессор");
        request.Rate = 1.25m;
        var updated = await ResponseAssert.OkAsync<TeacherDto>(
            await office.PutAsJsonAsync($"/api/v1/teachers/{created.Id}", request, Json), Json);
        var found = await ListAsync<TeacherDto>(
            office, $"teachers?departmentId={department}&positionId={request.PositionId}&search={request.LastName}");
        var deleted = await office.DeleteAsync($"/api/v1/teachers/{created.Id}");

        Assert.Equal(("Доцент", 0.5m, "Базы данных"),
            (created.PositionName, created.Rate, created.Specialization));
        Assert.Equal("Душанбе, улица Айни, 2", created.Personal!.Address);
        Assert.Equal(("Профессор", 1.25m), (updated.PositionName, updated.Rate));
        Assert.Equal(RecordActionsDto.Full, Assert.Single(found).Actions);
        Assert.Null(found[0].Personal);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await office.GetAsync($"/api/v1/teachers/{created.Id}")).StatusCode);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1.51)]
    [InlineData(0.333)]
    public async Task A_wrong_rate_is_refused(double rate)
    {
        var office = await SignInAsync("AcademicOffice");
        var request = await RequestAsync((await GroupAsync()).Specialty.DepartmentId);
        request.Rate = (decimal)rate;

        var response = await office.PostAsJsonAsync("/api/v1/teachers", request, Json);

        await ResponseAssert.ProblemAsync(response, HttpStatusCode.BadRequest, "validation_failed");
    }

    [Fact]
    public async Task What_a_teacher_points_to_cannot_be_removed()
    {
        var department = (await GroupAsync()).Specialty.DepartmentId;
        var office = await SignInAsync("AcademicOffice");
        var position = await CreateNamedAsync(office, "positions");
        var request = await RequestAsync(department);
        request.PositionId = position;
        await PostAsync<TeacherDto>(office, "teachers", request);

        var response = await office.DeleteAsync($"/api/v1/positions/{position}");

        await ResponseAssert.ProblemAsync(response, HttpStatusCode.Conflict, "record_in_use");
    }

    [Fact]
    public async Task A_teacher_with_an_account_is_not_removed()
    {
        var department = (await GroupAsync()).Specialty.DepartmentId;
        var office = await SignInAsync("AcademicOffice");
        var id = (await CreateTeacherAsync(office, department)).Id;
        await TeacherAsync(id);

        var response = await office.DeleteAsync($"/api/v1/teachers/{id}");

        await ResponseAssert.ProblemAsync(response, HttpStatusCode.Conflict, "record_in_use");
    }
}
