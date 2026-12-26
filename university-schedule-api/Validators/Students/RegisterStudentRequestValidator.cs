using FluentValidation;
using university_schedule_api.DTOs.Students;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Students;

public class RegisterStudentRequestValidator : AbstractValidator<RegisterStudentRequest>
{
    public RegisterStudentRequestValidator(TimeProvider time)
    {
        Include(new StudentRequestValidator(time));
        Include(new StudentOrderValidator());
        RuleFor(r => r.GroupId).Reference("Группа");
    }
}
