using FluentValidation;
using university_schedule_api.DTOs.Structure;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Structure;

public class DepartmentRequestValidator : AbstractValidator<DepartmentRequest>
{
    public DepartmentRequestValidator()
    {
        RuleFor(r => r.Name).RequiredText(200, "Название");
        RuleFor(r => r.FacultyId).Reference("Факультет");
    }
}
