using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Entities.Schedule;

namespace UniversityManagement.Api.Services.Schedule;

/// <summary>
/// A lecture of a stream is one pair for several groups and has a row of the schedule for each. The
/// rows are those of the same stream, semester and subject in the same slot.
/// </summary>
public class LectureRows(AppDbContext db)
{
    /// <summary>The other rows of the lecture, with their held pairs.</summary>
    /// <param name="entryId">The row to leave out; 0 for a new one.</param>
    /// <param name="assignment">Its assignment, with the curriculum item.</param>
    /// <param name="slot">Where the lecture is in the database now.</param>
    public async Task<List<ScheduleEntry>> OthersAsync(
        int entryId, TeachingAssignment assignment, ScheduleSlot slot, CancellationToken cancellationToken)
    {
        if (assignment.Stream is not { } stream)
        {
            return [];
        }

        var semesterId = assignment.SemesterId;
        var subjectId = assignment.CurriculumItem.SubjectId;
        return await db.ScheduleEntries
            .Include(e => e.Lesson)
            .Where(e => e.Id != entryId
                && e.Date == slot.Date
                && e.PairNumber == slot.PairNumber
                && e.ClassroomId == slot.ClassroomId
                && e.TeacherId == slot.TeacherId
                && e.TeachingAssignment.SemesterId == semesterId
                && e.TeachingAssignment.Stream == stream
                && e.TeachingAssignment.CurriculumItem.SubjectId == subjectId)
            .ToListAsync(cancellationToken);
    }
}
