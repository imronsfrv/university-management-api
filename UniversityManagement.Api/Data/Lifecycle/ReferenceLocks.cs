using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace UniversityManagement.Api.Data.Lifecycle;

/// <summary>
/// Keeps a record from being deleted while another request starts to use it, and the other way round.
/// Those who use a record do not wait for each other. Held until the current transaction ends.
/// </summary>
internal static class ReferenceLocks
{
    /// <param name="context">With a transaction already open.</param>
    /// <param name="deleted">The records about to be deleted.</param>
    /// <param name="used">The records new links lead to.</param>
    /// <param name="cancellationToken">Stops the waiting.</param>
    public static async Task AcquireAsync(
        DbContext context,
        IEnumerable<(Type Type, int Id)> deleted,
        IEnumerable<(Type Type, int Id)> used,
        CancellationToken cancellationToken)
    {
        var exclusive = deleted.Select(Name).ToHashSet();
        var locks = exclusive.Select(name => new { name, mode = "Exclusive" })
            .Concat(used.Select(Name).Distinct().Where(name => !exclusive.Contains(name))
                .Select(name => new { name, mode = "Shared" }))
            .ToList();
        if (locks.Count == 0)
        {
            return;
        }

        // Always in the same order, so that two requests do not wait for each other.
        var json = JsonSerializer.Serialize(locks);
        await context.Database.ExecuteSqlAsync(
            $"""
            DECLARE @name nvarchar(255), @mode nvarchar(32), @result int;
            DECLARE locks CURSOR LOCAL FAST_FORWARD FOR
                SELECT name, mode FROM OPENJSON({json})
                    WITH (name nvarchar(255) '$.name', mode nvarchar(32) '$.mode')
                ORDER BY name;
            OPEN locks;
            FETCH NEXT FROM locks INTO @name, @mode;
            WHILE @@FETCH_STATUS = 0
            BEGIN
                EXEC @result = sp_getapplock @Resource = @name, @LockMode = @mode,
                    @LockOwner = N'Transaction', @LockTimeout = 10000;
                IF @result < 0 THROW 51000, N'The data is locked by another change.', 1;
                FETCH NEXT FROM locks INTO @name, @mode;
            END;
            """,
            cancellationToken);
    }

    private static string Name((Type Type, int Id) record) => $"record:{record.Type.Name}:{record.Id}";
}
