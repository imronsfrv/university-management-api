using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.TestData;

[Collection(nameof(DatabaseCollection))]
public class TestDataSwitchTests(TestDatabase database)
{
    [Theory]
    [InlineData(false, TestUsers.Password)]
    [InlineData(true, null)]
    [InlineData(true, "weak")]
    public async Task Nothing_is_loaded_when_it_is_off_or_the_password_is_bad(bool enabled, string? password)
    {
        await LoadedTestData.Loader(database, password, enabled).StartAsync(default);

        await using var context = database.CreateContext();
        Assert.False(await context.Users.AnyAsync(u => u.Login == "admin1"));
    }
}
