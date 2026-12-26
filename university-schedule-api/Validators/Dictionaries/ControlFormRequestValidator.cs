using FluentValidation;
using university_schedule_api.DTOs.Dictionaries;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Dictionaries;

public class ControlFormRequestValidator : AbstractValidator<ControlFormRequest>
{
    public ControlFormRequestValidator() => RuleFor(r => r.Name).RequiredText(50, "Название");
}
