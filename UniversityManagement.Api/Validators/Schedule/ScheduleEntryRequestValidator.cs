using FluentValidation;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Schedule;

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
