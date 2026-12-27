using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Students;

[Collection(nameof(DatabaseCollection))]
public class StudentRegistrationTests(TestDatabase database) : StudentApiTest(database)
{
    [Fact]
    public async Task A_dean_registers_a_student_with_an_enrollment_order()
    {
        var group = await GroupAsync();
        var dean = await DeanAsync(group);

        var student = await RegisterAsync(dean, group.Id);
        var orders = await ListAsync<StudentMovementDto>(dean, $"studentMovements?studentId={student.Id}");

        Assert.Equal((group.Id, "Обучается"), (student.Group!.Id, student.StatusName));
        Assert.Equal(new DateOnly(2007, 3, 15), student.Personal!.BirthDate);
        Assert.True(student.Actions is { CanEdit: true, CanDelete: true });
        Assert.True(student.Access is { CanReadFullCard: true, CanReadDocuments: true, HasPhoto: false });
        Assert.Contains(StudentMovementType.Expelled, student.Access!.AllowedMovements);
        var order = Assert.Single(orders);
        Assert.Equal((StudentMovementType.Enrolled, "15-ст", Enrolled), (order.Type, order.OrderNumber, order.Date));
    }

    [Fact]
    public async Task A_dean_cannot_reach_another_faculty()
    {
        var own = await GroupAsync();
        var other = await GroupAsync();
        var dean = await DeanAsync(own);
        var otherDean = await DeanAsync(other);

        await ResponseAssert.ProblemAsync(
            await dean.PostAsJsonAsync("/api/v1/students", Registration(other.Id), Json),
            HttpStatusCode.Forbidden, "other_faculty");
        var theirs = await RegisterAsync(otherDean, other.Id);

        Assert.Equal(HttpStatusCode.NotFound, (await dean.GetAsync($"/api/v1/students/{theirs.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await dean.DeleteAsync($"/api/v1/students/{theirs.Id}")).StatusCode);
        Assert.Empty(await ListAsync<StudentDto>(dean, $"students?search={theirs.LastName}"));
    }

    [Fact]
    public async Task The_list_is_searched_filtered_and_sorted()
    {
        var group = await GroupAsync();
        var dean = await DeanAsync(group);
        var second = await RegisterAsync(dean, group.Id, "Я" + Unique());
        var first = await RegisterAsync(dean, group.Id, "А" + Unique());

        var all = await ListAsync<StudentDto>(dean, "students?pageSize=100");
        var filtered = await ListAsync<StudentDto>(dean,
            $"students?groupId={group.Id}&facultyId={FacultyOf(group)}&specialtyId={group.SpecialtyId}"
            + $"&course=1&studyForm=FullTime&statusId={first.StatusId}&sortBy=groupName");
        var found = await ListAsync<StudentDto>(dean, $"students?search={second.LastName} Фаррух&sortBy=statusName");

        Assert.Equal([first.Id, second.Id], all.Select(s => s.Id));
        Assert.Equal(2, filtered.Count);
        Assert.Equal(second.Id, Assert.Single(found).Id);
        Assert.All(all, s => Assert.Null(s.Personal));
    }

    [Fact]
    public async Task Wrong_data_is_rejected()
    {
        var group = await GroupAsync();
        var dean = await DeanAsync(group);
        var request = Registration(group.Id);
        request.FirstName = " ";
        request.Gender = null;
        request.BirthDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1);
        request.OrderNumber = "";
        request.Date = null;
        var ahead = Registration(group.Id);
        ahead.Date = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(2);
        var unknown = Registration(group.Id);
        unknown.CitizenshipCountryId = int.MaxValue;

        await ResponseAssert.ProblemAsync(
            await dean.PostAsJsonAsync("/api/v1/students", request, Json),
            HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(
            await dean.PostAsJsonAsync("/api/v1/students", ahead, Json),
            HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(
            await dean.PostAsJsonAsync("/api/v1/students", unknown, Json),
            HttpStatusCode.BadRequest, "related_not_found");
    }

    [Fact]
    public async Task Personal_data_is_changed_and_a_wrong_record_is_removed()
    {
        var group = await GroupAsync();
        var dean = await DeanAsync(group);
        var student = await RegisterAsync(dean, group.Id);
        await PostAsync<StudentParentDto>(dean, "studentParents",
            new StudentParentRequest(student.Id, "Раҳимова", "Нигина", null, "Мать", null, null, null));
        var request = Registration(group.Id);
        request.LastName = "Раҳимов";
        request.Village = "Навобод";

        var changed = await ResponseAssert.OkAsync<StudentDto>(
            await dean.PutAsJsonAsync($"/api/v1/students/{student.Id}", (StudentRequest)request, Json), Json);
        var deleted = await dean.DeleteAsync($"/api/v1/students/{student.Id}");

        Assert.Equal(("Раҳимов", "Навобод"), (changed.LastName, changed.Personal!.Village));
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        await using var context = Database.CreateContext();
        Assert.False(await context.Enrollments.AnyAsync(e => e.StudentId == student.Id));
        Assert.False(await context.StudentParents.AnyAsync(p => p.StudentId == student.Id));
        Assert.False(await context.StudentMovements.AnyAsync(m => m.StudentId == student.Id));
    }
}
