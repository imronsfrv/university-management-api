using FluentValidation;
using university_schedule_api.DTOs.Schedule;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Schedule;

public class LessonRequestValidator : AbstractValidator<LessonRequest>
{
    public LessonRequestValidator()
    {
        RuleFor(r => r.ScheduleEntryId).Reference("Пара расписания");
        RuleFor(r => r.Topic).OptionalText(300, "Тема");
    }
}
