using FluentValidation;
using UniversityManagement.Api.DTOs.Access;

namespace UniversityManagement.Api.Validators.Access;

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(r => r.CurrentPassword).NotEmpty().MaximumLength(PasswordRules.MaxLength).WithName("Текущий пароль");
        RuleFor(r => r.NewPassword).NewPassword();
    }
}
