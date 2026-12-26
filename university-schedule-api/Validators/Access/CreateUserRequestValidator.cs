using FluentValidation;
using university_schedule_api.DTOs.Access;

namespace university_schedule_api.Validators.Access;

public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(r => r.Login).Login();
        RuleFor(r => r.Password).NewPassword();
        RuleFor(r => r.DisplayName).DisplayName();
    }
}
