using FluentValidation;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Students;

public class StudentOrderValidator : AbstractValidator<IStudentOrder>
{
    public StudentOrderValidator()
    {
        RuleFor(r => r.OrderNumber).RequiredText(50, "Номер приказа");
        RuleFor(r => r.Date).NotNull().WithName("Дата приказа");
        RuleFor(r => r.Reason).OptionalText(500, "Причина");
    }
}
