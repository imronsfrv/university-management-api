using Microsoft.EntityFrameworkCore;
using university_schedule_api.Data;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Entities.Dictionaries;
using university_schedule_api.Errors;
using university_schedule_api.Exceptions;
using university_schedule_api.Services.Access.Permissions;

namespace university_schedule_api.Services.Dictionaries;

/// <summary>
/// Lesson types of the schedule are told apart by their kind of hours, so they may be renamed but
/// not deleted. Types added by users have no kind and behave like any dictionary.
/// </summary>
public class LessonTypeService(AppDbContext db, ICurrentAccess current)
    : DictionaryService<LessonType>(db, current)
{
    protected override async Task<IReadOnlyList<NamedItemDto>> CompleteAsync(
        IReadOnlyList<NamedItemDto> items, CancellationToken cancellationToken)
    {
        var completed = await base.CompleteAsync(items, cancellationToken);
        var ids = completed.Select(i => i.Id).ToList();
        var scheduled = await Db.LessonTypes
            .Where(t => ids.Contains(t.Id) && t.LoadType != null)
            .Select(t => t.Id)
            .ToListAsync(cancellationToken);

        return completed
            .Select(i => scheduled.Contains(i.Id)
                ? i with { Actions = i.Actions with { CanDelete = false } }
                : i)
            .ToList();
    }

    protected override Task RemoveDependentsAsync(LessonType entity, CancellationToken cancellationToken) =>
        entity.LoadType is null
            ? Task.CompletedTask
            : throw AppException.Conflict(ErrorKeys.LessonTypeForSchedule);
}
