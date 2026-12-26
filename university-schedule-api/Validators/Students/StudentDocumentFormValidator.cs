using FluentValidation;
using university_schedule_api.DTOs.Students;
using university_schedule_api.Services.Students;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Students;

/// <summary>What the file holds is checked by the service, which reads it.</summary>
public class StudentDocumentFormValidator : AbstractValidator<StudentDocumentForm>
{
    public StudentDocumentFormValidator()
    {
        RuleFor(r => r.StudentId).Reference("Студент");
        RuleFor(r => r.DocumentType).NotEmpty().MaximumLength(100).WithName("Вид документа");
        RuleFor(r => r.Series).OptionalText(30, "Серия");
        RuleFor(r => r.Number).OptionalText(50, "Номер");
        RuleFor(r => r.IssuedBy).OptionalText(250, "Кем выдан");
        RuleFor(r => r.Institution).OptionalText(250, "Учебное заведение");
        When(r => r.File is not null, () =>
        {
            RuleFor(r => r.File!.Length).LessThanOrEqualTo(StudentFileRules.MaxScanSize).OverridePropertyName("File")
                .WithMessage("Файл больше 10 МБ");
            RuleFor(r => r.File!.FileName).MaximumLength(StudentFileRules.MaxNameLength).OverridePropertyName("File")
                .WithName("Имя файла");
        });
    }
}
