using FluentValidation;
using UniversityManagement.Api.DTOs.Access;

namespace UniversityManagement.Api.Validators.Access;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    // Only limits, not password rules: an old password must keep working.
    public LoginRequestValidator()
    {
        RuleFor(r => r.Login).NotEmpty().MaximumLength(100).WithName("Логин");
        RuleFor(r => r.Password).NotEmpty().MaximumLength(PasswordRules.MaxLength).WithName("Пароль");
    }
}
