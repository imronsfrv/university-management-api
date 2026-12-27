using FluentValidation;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Schedule;

public class LessonRequestValidator : AbstractValidator<LessonRequest>
{
    public LessonRequestValidator()
    {
        RuleFor(r => r.ScheduleEntryId).Reference("Пара расписания");
        RuleFor(r => r.Topic).OptionalText(300, "Тема");
    }
}
