using FluentValidation;
using university_schedule_api.DTOs.Access;

namespace university_schedule_api.Validators.Access;

public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
{
    public ResetPasswordRequestValidator() => RuleFor(r => r.NewPassword).NewPassword();
}
