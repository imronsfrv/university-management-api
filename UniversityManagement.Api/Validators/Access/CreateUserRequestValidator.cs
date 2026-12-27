using FluentValidation;
using UniversityManagement.Api.DTOs.Access;

namespace UniversityManagement.Api.Validators.Access;

public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(r => r.Login).Login();
        RuleFor(r => r.Password).NewPassword();
        RuleFor(r => r.DisplayName).DisplayName();
    }
}
