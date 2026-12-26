using FluentValidation;
using university_schedule_api.DTOs.Students;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Students;

public class StudentOrderValidator : AbstractValidator<IStudentOrder>
{
    public StudentOrderValidator()
    {
        RuleFor(r => r.OrderNumber).RequiredText(50, "Номер приказа");
        RuleFor(r => r.Date).NotNull().WithName("Дата приказа");
        RuleFor(r => r.Reason).OptionalText(500, "Причина");
    }
}
