using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Students;

[Collection(nameof(DatabaseCollection))]
public class StudentMovementTests(TestDatabase database) : StudentApiTest(database)
{
    [Fact]
    public async Task Orders_move_a_student_and_change_the_status()
    {
        var first = await GroupAsync();
        var second = await SiblingAsync(first);
        var dean = await DeanAsync(first);
        var id = (await RegisterAsync(dean, first.Id)).Id;

        async Task<StudentDto> After(StudentMovementType type, int days, int? groupId = null)
        {
            var response = await OrderAsync(dean, id, type, Enrolled.AddDays(days), groupId);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            return await GetAsync<StudentDto>(dean, $"students/{id}");
        }

        var transferred = await After(StudentMovementType.Transferred, 10, second.Id);
        var onLeave = await After(StudentMovementType.AcademicLeave, 20);
        var back = await After(StudentMovementType.ReturnedFromLeave, 30);
        var expelled = await After(StudentMovementType.Expelled, 40);
        var reinstated = await After(StudentMovementType.Reinstated, 50, first.Id);
        var graduated = await After(StudentMovementType.Graduated, 60);

        Assert.Equal((second.Id, "Обучается"), (transferred.Group!.Id, transferred.StatusName));
        Assert.Equal((second.Id, "Академический отпуск"), (onLeave.Group!.Id, onLeave.StatusName));
        Assert.Equal("Обучается", back.StatusName);
        Assert.Equal((second.Id, "Отчислен"), (expelled.Group!.Id, expelled.StatusName));
        Assert.Equal((first.Id, "Обучается"), (reinstated.Group!.Id, reinstated.StatusName));
        Assert.Equal("Выпускник", graduated.StatusName);
        Assert.Empty(graduated.Access!.AllowedMovements);
        Assert.True(graduated.Actions is { CanEdit: true, CanDelete: false });

        var orders = await ListAsync<StudentMovementDto>(dean, $"studentMovements?studentId={id}");
        Assert.Equal(7, orders.Count);
        var transfer = orders.Single(o => o.Type == StudentMovementType.Transferred);
        Assert.Equal((first.Id, second.Id), (transfer.PreviousGroupId!.Value, transfer.GroupId));

        await using var context = Database.CreateContext();
        var periods = await context.Enrollments.Where(e => e.StudentId == id).OrderBy(e => e.Id).ToListAsync();
        Assert.Equal(
            [
                (first.Id, Enrolled, Enrolled.AddDays(10)),
                (second.Id, Enrolled.AddDays(10), Enrolled.AddDays(40)),
                (first.Id, Enrolled.AddDays(50), Enrolled.AddDays(60))
            ],
            periods.Select(e => (e.GroupId, e.EnrolledOn, e.ExpelledOn!.Value)));

        await ResponseAssert.ProblemAsync(
            await dean.DeleteAsync($"/api/v1/students/{id}"), HttpStatusCode.Conflict, "student_has_history");
    }

    [Fact]
    public async Task An_order_must_fit_the_status_the_dates_and_the_group()
    {
        var group = await GroupAsync();
        var dean = await DeanAsync(group);
        var id = (await RegisterAsync(dean, group.Id)).Id;
        var later = Enrolled.AddDays(1);

        await ResponseAssert.ProblemAsync(
            await OrderAsync(dean, id, StudentMovementType.Reinstated, later, group.Id),
            HttpStatusCode.Conflict, "movement_not_allowed");

        HttpResponseMessage[] wrong =
        [
            await OrderAsync(dean, id, StudentMovementType.Expelled, Enrolled.AddDays(-1)),
            await OrderAsync(dean, id, StudentMovementType.Transferred, later, group.Id),
            await OrderAsync(dean, id, StudentMovementType.Transferred, later),
            await OrderAsync(dean, id, StudentMovementType.Expelled, later, group.Id),
            await OrderAsync(dean, id, StudentMovementType.Enrolled, later)
        ];
        foreach (var response in wrong)
        {
            await ResponseAssert.ProblemAsync(response, HttpStatusCode.BadRequest, "validation_failed");
        }
    }

    [Fact]
    public async Task An_enrollment_order_is_refused_for_one_reason_only()
    {
        var group = await GroupAsync();
        var dean = await DeanAsync(group);
        var id = (await RegisterAsync(dean, group.Id)).Id;

        var response = await OrderAsync(dean, id, StudentMovementType.Enrolled, Enrolled.AddDays(1), group.Id);

        await ResponseAssert.ProblemAsync(response, HttpStatusCode.BadRequest, "validation_failed");
        var errors = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.GetProperty("errors");
        Assert.Equal("type", Assert.Single(errors.EnumerateObject()).Name);
    }

    [Fact]
    public async Task Only_who_manages_both_faculties_moves_a_student_between_them()
    {
        var from = await GroupAsync();
        var to = await GroupAsync();
        var dean = await DeanAsync(from);
        var newDean = await DeanAsync(to);
        var admin = await SignInAsync("Admin");
        var id = (await RegisterAsync(dean, from.Id)).Id;
        var date = Enrolled.AddDays(5);

        await ResponseAssert.ProblemAsync(
            await OrderAsync(dean, id, StudentMovementType.Transferred, date, to.Id),
            HttpStatusCode.Forbidden, "other_faculty");
        var moved = await OrderAsync(admin, id, StudentMovementType.Transferred, date, to.Id);

        Assert.Equal(HttpStatusCode.Created, moved.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await dean.GetAsync($"/api/v1/students/{id}")).StatusCode);
        Assert.Empty(await ListAsync<StudentMovementDto>(dean, $"studentMovements?studentId={id}"));
        Assert.Equal(to.Id, (await GetAsync<StudentDto>(newDean, $"students/{id}")).Group!.Id);
    }

    [Fact]
    public async Task A_typo_in_an_order_is_corrected()
    {
        var group = await GroupAsync();
        var dean = await DeanAsync(group);
        var id = (await RegisterAsync(dean, group.Id)).Id;
        var order = Assert.Single(await ListAsync<StudentMovementDto>(dean, $"studentMovements?studentId={id}"));

        var corrected = await ResponseAssert.OkAsync<StudentMovementDto>(
            await dean.PutAsJsonAsync($"/api/v1/studentMovements/{order.Id}",
                new StudentMovementCorrection("16-ст", "Опечатка в номере"), Json),
            Json);

        Assert.Equal(("16-ст", "Опечатка в номере", order.Date), (corrected.OrderNumber, corrected.Reason, corrected.Date));
        Assert.True(corrected.Actions is { CanEdit: true, CanDelete: false });
    }
}
