using FluentValidation;
using UniversityManagement.Api.DTOs.Dictionaries;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Dictionaries;

public class ControlFormRequestValidator : AbstractValidator<ControlFormRequest>
{
    public ControlFormRequestValidator() => RuleFor(r => r.Name).RequiredText(50, "Название");
}
