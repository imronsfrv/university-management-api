using FluentValidation;
using university_schedule_api.DTOs.Structure;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Structure;

public class SpecialtyRequestValidator : AbstractValidator<SpecialtyRequest>
{
    public SpecialtyRequestValidator()
    {
        RuleFor(r => r.Code).RequiredText(20, "Шифр");
        RuleFor(r => r.Name).RequiredText(200, "Название");
        RuleFor(r => r.DepartmentId).Reference("Кафедра");
    }
}
