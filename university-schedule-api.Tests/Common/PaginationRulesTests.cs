using university_schedule_api.DTOs.Common;
using university_schedule_api.Entities.Dictionaries;
using university_schedule_api.Errors;
using university_schedule_api.Exceptions;
using university_schedule_api.Extensions;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Tests.Common;

public class PaginationRulesTests
{
    private static readonly IQueryable<Country> Nothing = new List<Country>().AsQueryable();

    [Theory]
    [InlineData(0, 20, ErrorKeys.InvalidPage)]
    [InlineData(1, 0, ErrorKeys.InvalidPageSize)]
    [InlineData(1, PageRequest.MaxPageSize + 1, ErrorKeys.InvalidPageSize)]
    public async Task Wrong_page_or_size_is_rejected(int page, int size, string key)
    {
        var request = new PageRequest { Page = page, PageSize = size };

        var error = await Assert.ThrowsAsync<AppException>(() =>
            Nothing.OrderBy(c => c.Id).ToPagedResultAsync(request, c => c.Id, default));

        Assert.Equal(key, error.Key);
    }

    [Fact]
    public void Sorting_by_an_unlisted_field_is_rejected()
    {
        var request = new PageRequest { SortBy = "passwordHash" };

        var error = Assert.Throws<AppException>(() => new SortMap<Country>().Apply(Nothing, request));

        Assert.Equal(ErrorKeys.InvalidSort, error.Key);
    }
}
