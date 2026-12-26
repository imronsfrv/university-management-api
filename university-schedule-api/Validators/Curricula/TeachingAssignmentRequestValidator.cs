using FluentValidation;
using university_schedule_api.DTOs.Curricula;
using university_schedule_api.Enums;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Curricula;

public class TeachingAssignmentRequestValidator : AbstractValidator<TeachingAssignmentRequest>
{
    public TeachingAssignmentRequestValidator()
    {
        RuleFor(r => r.CurriculumItemId).Reference("Предмет плана");
        RuleFor(r => r.GroupId).Reference("Группа");
        RuleFor(r => r.TeacherId).Reference("Преподаватель");
        RuleFor(r => r.LoadType).IsInEnum().WithName("Вид нагрузки");
        RuleFor(r => r.Subgroup).InclusiveBetween((byte)1, (byte)2).WithName("Подгруппа");

        When(r => r.Stream is not null, () =>
        {
            RuleFor(r => r.Stream).GreaterThan((byte)0).WithName("Поток");
            RuleFor(r => r.Stream)
                .Must((request, _) => request.LoadType == LoadType.Lecture && request.Subgroup is null)
                .WithMessage("Поток указывают только для лекций всей группе");
        });
    }
}
