using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Tests.Infrastructure;
using UniversityManagement.Api.Tests.Samples;

namespace UniversityManagement.Api.Tests.Common;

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

    [Fact]
    public async Task Nothing_can_be_created_or_moved_outside_the_scope()
    {
        await using var context = database.CreateContext();
        var prefix = Guid.NewGuid().ToString("N")[..10];
        var service = new LimitedCountryService(context, prefix);
        var inside = await service.CreateAsync(new CountryRequest(prefix + "-inside"), default);
        var outside = "other-" + prefix;

        var created = await Assert.ThrowsAsync<AppException>(
            () => service.CreateAsync(new CountryRequest(outside), default));
        context.ChangeTracker.Clear();
        var moved = await Assert.ThrowsAsync<AppException>(
            () => service.UpdateAsync(inside.Id, new CountryRequest(outside), default));
        context.ChangeTracker.Clear();

        Assert.Equal((403, 403), (created.StatusCode, moved.StatusCode));
        Assert.False(await context.Countries.AnyAsync(c => c.Name == outside));
    }
}
