using FluentValidation;
using university_schedule_api.DTOs.Access;

namespace university_schedule_api.Validators.Access;

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(r => r.CurrentPassword).NotEmpty().MaximumLength(PasswordRules.MaxLength).WithName("Текущий пароль");
        RuleFor(r => r.NewPassword).NewPassword();
    }
}
