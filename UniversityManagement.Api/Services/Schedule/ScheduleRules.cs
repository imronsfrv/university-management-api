using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Schedule;

/// <summary>
/// What a pair takes from its teaching assignment: the group, the subgroup, the lesson type, the
/// teacher of a new pair unless another one is named, and the study week.
/// </summary>
public class ScheduleRules(AppDbContext db)
{
    /// <returns>The assignment with its curriculum item and semester.</returns>
    public async Task<TeachingAssignment> ApplyAsync(ScheduleEntry entry, CancellationToken cancellationToken)
    {
        var assignment = await db.TeachingAssignments.AsNoTracking()
            .Include(a => a.CurriculumItem)
            .Include(a => a.Semester)
            .FirstOrDefaultAsync(a => a.Id == entry.TeachingAssignmentId, cancellationToken)
            ?? throw AppException.BadRequest(ErrorKeys.RelatedNotFound);

        var semester = assignment.Semester;
        if (entry.Date < semester.StartDate || entry.Date > semester.EndDate)
        {
            throw FieldError.For("Date", "Дата должна быть внутри семестра этой дисциплины: "
                + $"{semester.StartDate:dd.MM.yyyy} - {semester.EndDate:dd.MM.yyyy}");
        }

        var lessonTypeId = await db.LessonTypes
            .Where(t => t.LoadType == assignment.LoadType)
            .Select(t => (int?)t.Id)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw FieldError.For("TeachingAssignmentId", "Этот вид нагрузки не ставится в расписание");

        entry.LessonTypeId = lessonTypeId;
        entry.GroupId = assignment.GroupId;
        entry.Subgroup = assignment.Subgroup;
        entry.Week = (byte)StudyWeeks.Number(semester.StartDate, entry.Date);
        if (entry.TeacherId == 0)
        {
            entry.TeacherId = assignment.TeacherId;
        }

        return assignment;
    }
}
