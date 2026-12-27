using FluentValidation;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Curricula;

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
