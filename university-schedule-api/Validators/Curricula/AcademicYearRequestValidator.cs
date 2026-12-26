using FluentValidation;
using university_schedule_api.DTOs.Curricula;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Curricula;

public class AcademicYearRequestValidator : AbstractValidator<AcademicYearRequest>
{
    public AcademicYearRequestValidator()
    {
        RuleFor(r => r.Name).RequiredText(20, "Название");
        RuleFor(r => r.StartDate).NotEmpty().WithName("Дата начала");
        RuleFor(r => r.EndDate).GreaterThan(r => r.StartDate)
            .WithMessage("Дата окончания должна быть позже даты начала");
    }
}
