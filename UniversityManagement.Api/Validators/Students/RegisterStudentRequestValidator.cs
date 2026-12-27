using FluentValidation;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Students;

public class RegisterStudentRequestValidator : AbstractValidator<RegisterStudentRequest>
{
    public RegisterStudentRequestValidator(TimeProvider time)
    {
        Include(new StudentRequestValidator(time));
        Include(new StudentOrderValidator());
        RuleFor(r => r.GroupId).Reference("Группа");
    }
}
