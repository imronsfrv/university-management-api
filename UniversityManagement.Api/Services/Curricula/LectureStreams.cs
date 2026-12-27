using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Curricula;

/// <summary>
/// A stream is one lecture for several groups: its assignments share the semester, the subject and
/// the number, and therefore the teacher and the number of hours.
/// </summary>
public class LectureStreams(AppDbContext db)
{
    /// <summary>
    /// The other assignments of the stream that need the new teacher of this one. An assignment that
    /// only joins the stream has to agree with it instead. Call it after the semester is set.
    /// </summary>
    public async Task<IReadOnlyList<TeachingAssignment>> MatchAsync(
        TeachingAssignment assignment, CancellationToken cancellationToken)
    {
        if (assignment.Stream is not { } stream)
        {
            return [];
        }

        var item = await db.CurriculumItems.AsNoTracking()
            .FirstAsync(i => i.Id == assignment.CurriculumItemId, cancellationToken);
        var others = await db.TeachingAssignments
            .Include(a => a.CurriculumItem)
            .Where(a => a.Id != assignment.Id
                && a.SemesterId == assignment.SemesterId
                && a.Stream == stream
                && a.CurriculumItem.SubjectId == item.SubjectId)
            .ToListAsync(cancellationToken);
        if (others.Count == 0)
        {
            return [];
        }

        var entry = db.Entry(assignment);
        var joins = assignment.Id == 0
            || entry.Property(a => a.Stream).IsModified
            || entry.Property(a => a.CurriculumItemId).IsModified
            || entry.Property(a => a.GroupId).IsModified;

        if (joins && others.Any(a => a.CurriculumItem.LectureHours != item.LectureHours))
        {
            throw FieldError.For("Stream", "У групп одного потока должно быть одинаковое число часов лекций");
        }

        var differing = others.Where(a => a.TeacherId != assignment.TeacherId).ToList();
        if (differing.Count > 0 && (joins || !entry.Property(a => a.TeacherId).IsModified))
        {
            throw FieldError.For("TeacherId", "Лекции этого потока читает другой преподаватель");
        }

        return differing;
    }
}
