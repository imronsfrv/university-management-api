using FluentValidation;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Curricula;

public class CurriculumRequestValidator : AbstractValidator<CurriculumRequest>
{
    public CurriculumRequestValidator()
    {
        RuleFor(r => r.Name).RequiredText(200, "Название");
        RuleFor(r => r.SpecialtyId).Reference("Специальность");
        RuleFor(r => r.AdmissionYear).InclusiveBetween((short)1990, (short)2100).WithName("Год поступления");
        RuleFor(r => r.StudyForm).IsInEnum().WithName("Форма обучения");
    }
}
