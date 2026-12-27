using FluentValidation;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Structure;

public class BuildingRequestValidator : AbstractValidator<BuildingRequest>
{
    public BuildingRequestValidator()
    {
        RuleFor(r => r.Name).RequiredText(100, "Название");
        RuleFor(r => r.Address).OptionalText(300, "Адрес");
    }
}
