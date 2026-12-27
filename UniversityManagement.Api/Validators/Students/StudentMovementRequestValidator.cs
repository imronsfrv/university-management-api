using FluentValidation;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Validators.Students;

public class StudentMovementRequestValidator : AbstractValidator<StudentMovementRequest>
{
    public StudentMovementRequestValidator()
    {
        Include(new StudentOrderValidator());
        RuleFor(r => r.StudentId).GreaterThan(0).WithName("Студент");
        RuleFor(r => r.Type).NotNull().IsInEnum().WithName("Вид приказа");
        RuleFor(r => r.Type).NotEqual(StudentMovementType.Enrolled)
            .WithMessage("Зачисление оформляется при регистрации студента");

        When(r => r.Type is StudentMovementType.Transferred or StudentMovementType.Reinstated,
            () => RuleFor(r => r.GroupId).NotNull().GreaterThan(0).WithName("Группа"));
        // Not for a wrong kind of order: that is what has to be corrected first.
        When(r => r.Type is StudentMovementType.AcademicLeave or StudentMovementType.ReturnedFromLeave
                or StudentMovementType.Expelled or StudentMovementType.Graduated,
            () => RuleFor(r => r.GroupId).Null().WithMessage("Для этого приказа группа не указывается"));
    }
}
