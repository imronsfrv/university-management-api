using FluentValidation;
using UniversityManagement.Api.DTOs.Access;

namespace UniversityManagement.Api.Validators.Access;

public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
{
    public ResetPasswordRequestValidator() => RuleFor(r => r.NewPassword).NewPassword();
}
