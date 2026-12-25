using FluentValidation;
using university_schedule_api.DTOs.Access;

namespace university_schedule_api.Validators.Access;

public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(r => r.Login).Login();
        RuleFor(r => r.DisplayName).DisplayName();
    }
}
