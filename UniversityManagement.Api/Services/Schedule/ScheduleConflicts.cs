using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;

namespace UniversityManagement.Api.Services.Schedule;

/// <summary>
/// A classroom, a teacher and a group can have only one pair at a time. Rows of one stream lecture do
/// not clash, and neither do different subgroups of a group.
/// </summary>
public class ScheduleConflicts(AppDbContext db)
{
    /// <param name="rows">
    /// The rows about to be saved: of one pair or lecture, in one slot or in several.
    /// </param>
    /// <param name="assignment">The assignment of the pair, with the curriculum item.</param>
    public async Task EnsureFreeAsync(
        IReadOnlyList<ScheduleEntry> rows, TeachingAssignment assignment, CancellationToken cancellationToken)
    {
        var ownIds = rows.Select(r => r.Id).ToList();
        var clashes = new Dictionary<string, List<string>>();
        foreach (var slot in rows
            .GroupBy(r => new ScheduleSlot(r.Date, r.PairNumber, r.ClassroomId, r.TeacherId))
            .OrderBy(g => g.Key.Date)
            .ThenBy(g => g.Key.PairNumber))
        {
            await AddAsync(clashes, slot.Key, slot.ToList(), ownIds, assignment, cancellationToken);
        }

        if (clashes.Count > 0)
        {
            throw new AppException(StatusCodes.Status409Conflict, ErrorKeys.ScheduleConflict,
                clashes.ToDictionary(c => c.Key, c => c.Value.ToArray()));
        }
    }

    private async Task AddAsync(
        Dictionary<string, List<string>> clashes,
        ScheduleSlot slot,
        List<ScheduleEntry> rows,
        List<int> ownIds,
        TeachingAssignment assignment,
        CancellationToken cancellationToken)
    {
        var groupIds = rows.Select(r => r.GroupId).ToList();
        var others = await db.ScheduleEntries
            .Where(e => e.Date == slot.Date && e.PairNumber == slot.PairNumber && !ownIds.Contains(e.Id)
                && (e.ClassroomId == slot.ClassroomId || e.TeacherId == slot.TeacherId
                    || groupIds.Contains(e.GroupId)))
            .Select(e => new
            {
                e.ClassroomId,
                e.TeacherId,
                e.GroupId,
                e.Subgroup,
                e.TeachingAssignment.SemesterId,
                e.TeachingAssignment.Stream,
                e.TeachingAssignment.CurriculumItem.SubjectId,
                Subject = e.TeachingAssignment.CurriculumItem.Subject.Name,
                Group = e.Group.Name,
                Teacher = (e.Teacher.LastName + " " + e.Teacher.FirstName + " " + e.Teacher.MiddleName).Trim()
            })
            .ToListAsync(cancellationToken);

        foreach (var other in others)
        {
            var sameLecture = assignment.Stream is not null
                && other.Stream == assignment.Stream
                && other.SemesterId == assignment.SemesterId
                && other.SubjectId == assignment.CurriculumItem.SubjectId
                && other.ClassroomId == slot.ClassroomId
                && other.TeacherId == slot.TeacherId;
            var when = $"{slot.Date:dd.MM.yyyy}, пара {slot.PairNumber}";
            var pair = $"«{other.Subject}», группа {other.Group}, {other.Teacher}";

            if (other.ClassroomId == slot.ClassroomId && !sameLecture)
            {
                Add("classroomId", $"{when}. Аудитория занята: {pair}");
            }

            if (other.TeacherId == slot.TeacherId && !sameLecture)
            {
                Add("teacherId", $"{when}. Преподаватель занят: {pair}");
            }

            if (rows.Any(r => r.GroupId == other.GroupId
                && (r.Subgroup is null || other.Subgroup is null || r.Subgroup == other.Subgroup)))
            {
                Add("teachingAssignmentId", $"{when}. Группа занята: {pair}");
            }
        }

        void Add(string field, string message)
        {
            if (!clashes.TryGetValue(field, out var messages))
            {
                clashes[field] = messages = [];
            }

            messages.Add(message);
        }
    }
}
