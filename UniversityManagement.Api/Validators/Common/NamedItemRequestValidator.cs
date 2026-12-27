using FluentValidation;
using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.Validators.Common;

/// <summary>
/// Generic, so that the validator scan skips it: every table has its own length of the name.
/// </summary>
public class NamedItemRequestValidator<TEntity> : AbstractValidator<NamedItemRequest>
{
    public NamedItemRequestValidator(int maxLength) => RuleFor(r => r.Name).RequiredText(maxLength, "Название");
}
