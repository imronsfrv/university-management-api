using Microsoft.EntityFrameworkCore;
using university_schedule_api.Data;
using university_schedule_api.Entities.Curricula;
using university_schedule_api.Entities.Schedule;
using university_schedule_api.Errors;
using university_schedule_api.Exceptions;

namespace university_schedule_api.Services.Schedule;

/// <summary>
/// A classroom, a teacher and a group can have only one pair at a time. Rows of one stream lecture do
/// not clash, and neither do different subgroups of a group.
/// </summary>
public class ScheduleConflicts(AppDbContext db)
{
    /// <param name="rows">The rows about to be saved, all in one slot and of one lecture or pair.</param>
    /// <param name="assignment">The assignment of the pair, with the curriculum item.</param>
    public async Task EnsureFreeAsync(
        IReadOnlyList<ScheduleEntry> rows, TeachingAssignment assignment, CancellationToken cancellationToken)
    {
        var slot = rows[0];
        var ownIds = rows.Select(r => r.Id).ToList();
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

        var clashes = new Dictionary<string, List<string>>();
        foreach (var other in others)
        {
            var sameLecture = assignment.Stream is not null
                && other.Stream == assignment.Stream
                && other.SemesterId == assignment.SemesterId
                && other.SubjectId == assignment.CurriculumItem.SubjectId
                && other.ClassroomId == slot.ClassroomId
                && other.TeacherId == slot.TeacherId;
            var pair = $"«{other.Subject}», группа {other.Group}, {other.Teacher}";

            if (other.ClassroomId == slot.ClassroomId && !sameLecture)
            {
                Add("classroomId", $"Аудитория занята: {pair}");
            }

            if (other.TeacherId == slot.TeacherId && !sameLecture)
            {
                Add("teacherId", $"Преподаватель занят: {pair}");
            }

            if (rows.Any(r => r.GroupId == other.GroupId
                && (r.Subgroup is null || other.Subgroup is null || r.Subgroup == other.Subgroup)))
            {
                Add("teachingAssignmentId", $"Группа занята: {pair}");
            }
        }

        if (clashes.Count > 0)
        {
            throw new AppException(StatusCodes.Status409Conflict, ErrorKeys.ScheduleConflict,
                clashes.ToDictionary(c => c.Key, c => c.Value.ToArray()));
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
