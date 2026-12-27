using FluentValidation;
using UniversityManagement.Api.DTOs.Access;

namespace UniversityManagement.Api.Validators.Access;

public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(r => r.Login).Login();
        RuleFor(r => r.DisplayName).DisplayName();
    }
}
