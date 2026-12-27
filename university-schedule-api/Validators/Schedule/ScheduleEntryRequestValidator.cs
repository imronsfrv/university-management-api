using FluentValidation;
using university_schedule_api.DTOs.Schedule;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Schedule;

public class ScheduleEntryRequestValidator : AbstractValidator<ScheduleEntryRequest>
{
    public ScheduleEntryRequestValidator()
    {
        RuleFor(r => r.TeachingAssignmentId).Reference("Дисциплина");
        RuleFor(r => r.Date).NotEmpty().WithName("Дата");
        RuleFor(r => r.PairNumber).PairNumber("Пара");
        RuleFor(r => r.ClassroomId).Reference("Аудитория");
        RuleFor(r => r.TeacherId).GreaterThan(0).WithName("Преподаватель");
    }
}
