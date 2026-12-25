using Microsoft.EntityFrameworkCore;
using Moq;
using university_schedule_api.Data;
using university_schedule_api.Entities.Dictionaries;
using university_schedule_api.Entities.Structure;
using university_schedule_api.Enums;
using university_schedule_api.Errors;
using university_schedule_api.Exceptions;
using university_schedule_api.Services.CurrentUser;
using university_schedule_api.Tests.Infrastructure;

namespace university_schedule_api.Tests.Lifecycle;

[Collection(nameof(DatabaseCollection))]
public class SoftDeleteTests(TestDatabase database)
{
    [Fact]
    public async Task Dates_are_set_and_removal_only_marks_the_record()
    {
        await using var context = database.CreateContext(new Mock<ICurrentUser>().Object);
        var country = new Country { Name = Unique() };
        context.Add(country);
        await context.SaveChangesAsync();
        var created = country.CreatedAt;
        Assert.NotEqual(default, created);
        Assert.Null(country.UpdatedAt);

        context.Update(country);
        await context.SaveChangesAsync();
        Assert.Null(country.UpdatedAt);

        country.Name = Unique();
        await context.SaveChangesAsync();
        Assert.NotNull(country.UpdatedAt);

        context.Remove(country);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        Assert.False(await context.Countries.AnyAsync(c => c.Id == country.Id));
        var stored = await context.Countries.IgnoreQueryFilters().SingleAsync(c => c.Id == country.Id);
        Assert.True(stored.IsDeleted);
        Assert.Equal(created, stored.CreatedAt);

        var logged = await context.AuditLogEntries
            .Where(e => e.EntityName == nameof(Country) && e.EntityId == country.Id)
            .OrderByDescending(e => e.Id)
            .FirstAsync();
        Assert.Equal(AuditOperation.Deleted, logged.Operation);
        Assert.DoesNotContain("isDeleted", logged.Changes);

        // The name of a deleted record is free again.
        context.Add(new Country { Name = country.Name });
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task A_record_in_use_cannot_be_removed_and_a_removed_one_cannot_be_used()
    {
        await using var context = database.CreateContext();
        var faculty = new Faculty { Name = Unique() };
        var department = new Department { Name = Unique(), Faculty = faculty };
        context.Add(department);
        await context.SaveChangesAsync();

        context.Remove(faculty);
        Assert.Equal(ErrorKeys.RecordInUse, (await FailAsync(context)).Key);
        context.ChangeTracker.Clear();

        // Together with what uses it, it can.
        context.Remove(await context.Departments.SingleAsync(d => d.Id == department.Id));
        context.Remove(await context.Faculties.SingleAsync(f => f.Id == faculty.Id));
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        context.Add(new Department { Name = Unique(), FacultyId = faculty.Id });
        Assert.Equal(ErrorKeys.RelatedNotFound, (await FailAsync(context)).Key);
    }

    private static Task<AppException> FailAsync(AppDbContext context) =>
        Assert.ThrowsAsync<AppException>(() => context.SaveChangesAsync());

    private static string Unique() => Guid.NewGuid().ToString("N")[..20];
}
