using FluentValidation;
using university_schedule_api.DTOs.Attendances;

namespace university_schedule_api.Validators.Attendances;

public class AttendanceSheetRequestValidator : AbstractValidator<AttendanceSheetRequest>
{
    public AttendanceSheetRequestValidator()
    {
        RuleFor(r => r.Marks).NotEmpty().WithName("Отметки");
        RuleFor(r => r.Marks)
            .Must(marks => marks.Select(m => m.StudentId).Distinct().Count() == marks.Count)
            .When(r => r.Marks is not null && r.Marks.All(m => m is not null))
            .WithMessage("Студент указан несколько раз");
        RuleForEach(r => r.Marks).NotNull().SetValidator(new AttendanceMarkRequestValidator());
    }
}
