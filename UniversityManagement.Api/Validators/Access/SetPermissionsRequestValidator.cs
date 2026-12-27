using FluentValidation;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Validators.Access;

public class SetPermissionsRequestValidator : AbstractValidator<SetPermissionsRequest>
{
    public SetPermissionsRequestValidator()
    {
        RuleFor(r => r.Permissions).NotNull().WithName("Права");
        RuleForEach(r => r.Permissions).ChildRules(permission =>
        {
            permission.RuleFor(p => p.Scope).IsInEnum().WithName("Область");
            permission.RuleFor(p => p.FacultyId)
                .NotNull().When(p => p.Scope == PermissionScope.Faculty)
                .WithMessage("Укажите факультет");
            permission.RuleFor(p => p.FacultyId)
                .Null().When(p => p.Scope != PermissionScope.Faculty)
                .WithMessage("Факультет указывается только для области «свой факультет»");
        });
    }
}
