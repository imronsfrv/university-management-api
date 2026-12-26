using FluentValidation;
using university_schedule_api.DTOs.Curricula;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Curricula;

public class SubgroupListRequestValidator : AbstractValidator<SubgroupListRequest>
{
    public SubgroupListRequestValidator()
    {
        RuleFor(r => r.StudentIds).NotNull().WithName("Студенты");
        RuleFor(r => r.StudentIds)
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .When(r => r.StudentIds is not null)
            .WithMessage("Студент указан несколько раз");
        RuleForEach(r => r.StudentIds).Reference("Студент");
    }
}
