using FluentValidation;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Structure;

public class SpecialtyRequestValidator : AbstractValidator<SpecialtyRequest>
{
    public SpecialtyRequestValidator()
    {
        RuleFor(r => r.Code).RequiredText(20, "Шифр");
        RuleFor(r => r.Name).RequiredText(200, "Название");
        RuleFor(r => r.DepartmentId).Reference("Кафедра");
    }
}
