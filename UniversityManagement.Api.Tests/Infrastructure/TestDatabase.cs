using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Data.Audit;
using UniversityManagement.Api.Data.Lifecycle;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Services.CurrentUser;

namespace UniversityManagement.Api.Tests.Infrastructure;

/// <summary>
/// Drops and recreates the UniversityTest database from the scripts in db/, once per test run.
/// The server and password come from the same connection string the API uses.
/// </summary>
public partial class TestDatabase : IAsyncLifetime
{
    // Fixed on purpose: this database is deleted on every run.
    private const string Name = "UniversityTest";

    private string _connectionString = null!;

    public string ConnectionString => _connectionString;

    public async Task InitializeAsync()
    {
        var configured = new ConfigurationBuilder()
            .AddUserSecrets<TestDatabase>()
            .AddEnvironmentVariables()
            .Build()
            .GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is not set.");

        _connectionString = new SqlConnectionStringBuilder(configured) { InitialCatalog = Name }.ConnectionString;

        await using (var server = new SqlConnection(
            new SqlConnectionStringBuilder(configured) { InitialCatalog = "master" }.ConnectionString))
        {
            await server.OpenAsync();
            await ExecuteAsync(server, $"""
                IF DB_ID(N'{Name}') IS NOT NULL
                BEGIN
                    ALTER DATABASE {Name} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    DROP DATABASE {Name};
                END;
                CREATE DATABASE {Name};
                """);
        }

        await using var database = new SqlConnection(_connectionString);
        await database.OpenAsync();
        foreach (var script in Directory.GetFiles(ScriptsDirectory(), "*.sql").Order(StringComparer.Ordinal))
        {
            // The scripts name the real database; here they must run in the test one.
            var sql = UseStatement().Replace(await File.ReadAllTextAsync(script), "");
            foreach (var batch in BatchSeparator().Split(sql).Where(b => !string.IsNullOrWhiteSpace(b)))
            {
                await ExecuteAsync(database, batch);
            }
        }
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public AppDbContext CreateContext(ICurrentUser? currentUser = null)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(_connectionString);
        options.AddAppInterceptors(
            new EntityLifecycleInterceptor(TimeProvider.System),
            currentUser is null ? null : new AuditInterceptor(currentUser));

        return new AppDbContext(options.Options);
    }

    private static async Task ExecuteAsync(SqlConnection connection, string sql)
    {
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private static string ScriptsDirectory()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var scripts = Path.Combine(directory.FullName, "db");
            if (Directory.Exists(scripts))
            {
                return scripts;
            }
        }

        throw new DirectoryNotFoundException("The db/ folder with SQL scripts was not found.");
    }

    [GeneratedRegex(@"^[ \t]*use[ \t]+\w+[ \t]*;?[ \t]*\r?$", RegexOptions.IgnoreCase | RegexOptions.Multiline)]
    private static partial Regex UseStatement();

    [GeneratedRegex(@"^[ \t]*GO[ \t]*\r?$", RegexOptions.IgnoreCase | RegexOptions.Multiline)]
    private static partial Regex BatchSeparator();
}

[CollectionDefinition(nameof(DatabaseCollection))]
public class DatabaseCollection : ICollectionFixture<TestDatabase>;
