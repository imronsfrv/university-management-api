using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;

namespace UniversityManagement.Api.Services.Common;

/// <summary>
/// One change of its kind at a time, so that two requests of the very same moment do not both pass a
/// check. Held until the current transaction ends.
/// </summary>
public abstract class TransactionLock(AppDbContext db, string resource)
{
    public Task AcquireAsync(CancellationToken cancellationToken) => db.Database.ExecuteSqlAsync(
        $"""
        DECLARE @result int;
        EXEC @result = sp_getapplock @Resource = {resource}, @LockMode = N'Exclusive',
            @LockOwner = N'Transaction', @LockTimeout = 10000;
        IF @result < 0 THROW 51000, N'The data is locked by another change.', 1;
        """,
        cancellationToken);
}
