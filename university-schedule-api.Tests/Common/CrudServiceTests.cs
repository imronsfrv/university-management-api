using FluentValidation;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Errors;
using university_schedule_api.Exceptions;
using university_schedule_api.Tests.Infrastructure;
using university_schedule_api.Tests.Samples;

namespace university_schedule_api.Tests.Common;

[Collection(nameof(DatabaseCollection))]
public class CrudServiceTests(TestDatabase database)
{
    [Fact]
    public async Task Pages_are_counted_sorted_and_do_not_overlap()
    {
        await using var context = database.CreateContext();
        var service = new CountryService(context);
        var prefix = Guid.NewGuid().ToString("N")[..10];
        foreach (var letter in "cadbe")
        {
            await service.CreateAsync(new CountryRequest($"{prefix}-{letter}"), default);
        }

        PageRequest Page(int number) => new() { Page = number, PageSize = 2, Search = prefix, SortBy = "name" };
        var first = await service.GetPageAsync(Page(1), default);
        var second = await service.GetPageAsync(Page(2), default);
        var last = await service.GetPageAsync(Page(3), default);
        var beyond = await service.GetPageAsync(Page(int.MaxValue), default);

        Assert.Equal((5, 3, true, false), (first.TotalCount, first.TotalPages, first.HasNext, first.HasPrevious));
        Assert.Equal(
            "abcde",
            string.Concat(first.Items.Concat(second.Items).Concat(last.Items).Select(c => c.Name[^1])));
        Assert.False(last.HasNext);
        Assert.Empty(beyond.Items);

        var reversed = await service.GetPageAsync(
            new PageRequest { Search = prefix, SortBy = "NAME", Descending = true }, default);
        Assert.Equal("edcba", string.Concat(reversed.Items.Select(c => c.Name[^1])));
    }

    [Fact]
    public async Task Create_update_and_delete_go_through_validation_and_not_found()
    {
        await using var context = database.CreateContext();
        var service = new CountryService(context);

        await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(new CountryRequest(""), default));

        var created = await service.CreateAsync(new CountryRequest(Guid.NewGuid().ToString("N")), default);
        var updated = await service.UpdateAsync(created.Id, new CountryRequest(Guid.NewGuid().ToString("N")), default);
        Assert.NotEqual(created.Name, updated.Name);

        await service.DeleteAsync(created.Id, default);

        var error = await Assert.ThrowsAsync<AppException>(() => service.GetByIdAsync(created.Id, default));
        Assert.Equal(ErrorKeys.NotFound, error.Key);
        await Assert.ThrowsAsync<AppException>(() => service.DeleteAsync(created.Id, default));
        Assert.True(await context.Countries.IgnoreQueryFilters().AnyAsync(c => c.Id == created.Id && c.IsDeleted));
    }
}
