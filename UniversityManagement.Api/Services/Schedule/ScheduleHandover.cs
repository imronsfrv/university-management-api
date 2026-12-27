using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Schedule;

/// <summary>
/// Pairs follow their assignment to a new teacher, from today on. Past and held pairs keep the one
/// they had, and so do pairs that somebody else already replaces.
/// </summary>
public class ScheduleHandover(
    AppDbContext db, ScheduleLock scheduleLock, ScheduleConflicts conflicts, UniversityCalendar calendar)
{
    /// <param name="previousTeachers">The former teacher of each changed assignment, by its id.</param>
    /// <param name="teacherId">The new teacher of all of them: one assignment or a whole stream.</param>
    public async Task ApplyAsync(
        IReadOnlyDictionary<int, int> previousTeachers, int teacherId, CancellationToken cancellationToken)
    {
        await scheduleLock.AcquireAsync(cancellationToken);

        var ids = previousTeachers.Keys.ToList();
        var today = calendar.Today;
        var upcoming = await db.ScheduleEntries
            .Where(e => ids.Contains(e.TeachingAssignmentId) && e.Date >= today && e.Lesson == null)
            .ToListAsync(cancellationToken);
        var rows = upcoming.Where(e => e.TeacherId == previousTeachers[e.TeachingAssignmentId]).ToList();
        if (rows.Count == 0)
        {
            return;
        }

        foreach (var row in rows)
        {
            row.TeacherId = teacherId;
        }

        // The assignments of a stream share what matters for clashes, so any of them will do.
        var assignment = await db.TeachingAssignments.AsNoTracking()
            .Include(a => a.CurriculumItem)
            .FirstAsync(a => a.Id == rows[0].TeachingAssignmentId, cancellationToken);
        await conflicts.EnsureFreeAsync(rows, assignment, cancellationToken);
    }
}
