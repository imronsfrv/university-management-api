using FluentValidation;
using university_schedule_api.DTOs.Students;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Students;

public class StudentMovementCorrectionValidator : AbstractValidator<StudentMovementCorrection>
{
    public StudentMovementCorrectionValidator()
    {
        RuleFor(r => r.OrderNumber).RequiredText(50, "Номер приказа");
        RuleFor(r => r.Reason).OptionalText(500, "Причина");
    }
}
