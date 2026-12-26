using FluentValidation;
using university_schedule_api.DTOs.Structure;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Structure;

public class BuildingRequestValidator : AbstractValidator<BuildingRequest>
{
    public BuildingRequestValidator()
    {
        RuleFor(r => r.Name).RequiredText(100, "Название");
        RuleFor(r => r.Address).OptionalText(300, "Адрес");
    }
}
