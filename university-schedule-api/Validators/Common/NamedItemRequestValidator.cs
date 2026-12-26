using FluentValidation;
using university_schedule_api.DTOs.Common;

namespace university_schedule_api.Validators.Common;

/// <summary>
/// Generic, so that the validator scan skips it: every table has its own length of the name.
/// </summary>
public class NamedItemRequestValidator<TEntity> : AbstractValidator<NamedItemRequest>
{
    public NamedItemRequestValidator(int maxLength) => RuleFor(r => r.Name).RequiredText(maxLength, "Название");
}
