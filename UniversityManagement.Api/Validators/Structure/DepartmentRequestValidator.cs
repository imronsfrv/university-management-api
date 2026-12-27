using FluentValidation;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Structure;

public class DepartmentRequestValidator : AbstractValidator<DepartmentRequest>
{
    public DepartmentRequestValidator()
    {
        RuleFor(r => r.Name).RequiredText(200, "Название");
        RuleFor(r => r.FacultyId).Reference("Факультет");
    }
}
