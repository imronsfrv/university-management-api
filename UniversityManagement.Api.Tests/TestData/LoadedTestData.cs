using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using UniversityManagement.Api.Options.TestData;
using UniversityManagement.Api.Services.TestData;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.TestData;

/// <summary>
/// The test data in a fresh test database, loaded once for the whole class. It needs an empty database,
/// so the database is created again before it and after it.
/// </summary>
public class LoadedTestData(TestDatabase database) : IAsyncLifetime
{
    /// <summary>The middle of a semester, so that there is something of everything.</summary>
    public static readonly DateOnly Today = new(2026, 11, 18);

    public bool IsLoaded { get; private set; }

    public async Task InitializeAsync()
    {
        await RecreateAsync();
        await TestUsers.CreateAsync(database, "SuperAdmin");
        IsLoaded = await Loader(database, TestUsers.Password).LoadAsync(default);
    }

    public Task DisposeAsync() => RecreateAsync();

    public static TestDataLoader Loader(TestDatabase database, string? password, bool enabled = true) => new(
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = database.ConnectionString
            })
            .Build(),
        Microsoft.Extensions.Options.Options.Create(new TestDataOptions { Enabled = enabled, Password = password }),
        new FixedClock(Today),
        NullLogger<TestDataLoader>.Instance);

    private async Task RecreateAsync()
    {
        await database.InitializeAsync();

        // The connections of the dropped database are dead.
        SqlConnection.ClearAllPools();
    }

    private sealed class FixedClock(DateOnly today) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(today, new TimeOnly(9, 0), TimeSpan.Zero);
    }
}
