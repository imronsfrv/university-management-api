using FluentValidation;
using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Attendances;

public class AttendanceMarkRequestValidator : AbstractValidator<AttendanceMarkRequest>
{
    public AttendanceMarkRequestValidator()
    {
        RuleFor(m => m.StudentId).Reference("Студент");
        RuleFor(m => m.Status).IsInEnum().WithName("Отметка");
        RuleFor(m => m.Reason).OptionalText(250, "Причина");
        RuleFor(m => m.Reason).NotEmpty()
            .When(m => m.Status == AttendanceStatus.Excused)
            .WithMessage("Укажите уважительную причину: справка, заявление");
        RuleFor(m => m.Reason).Must(string.IsNullOrWhiteSpace)
            .When(m => m.Status is null or AttendanceStatus.Present)
            .WithMessage("Причина указывается только при пропуске или опоздании");
    }
}
