using Microsoft.EntityFrameworkCore;
using university_schedule_api.Data;

namespace university_schedule_api.Services.Schedule;

/// <summary>
/// One change of the schedule at a time: otherwise two requests of the very same moment would both
/// find the classroom or the teacher free. Held until the current transaction ends.
/// </summary>
public class ScheduleLock(AppDbContext db)
{
    public Task AcquireAsync(CancellationToken cancellationToken) => db.Database.ExecuteSqlRawAsync(
        """
        DECLARE @result int;
        EXEC @result = sp_getapplock @Resource = N'schedule', @LockMode = N'Exclusive',
            @LockOwner = N'Transaction', @LockTimeout = 10000;
        IF @result < 0 THROW 51000, N'The schedule is locked by another change.', 1;
        """,
        cancellationToken);
}
