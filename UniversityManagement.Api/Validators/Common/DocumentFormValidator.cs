using FluentValidation;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Validators.Common;

/// <summary>What the file holds is checked by the service, which reads it.</summary>
public abstract class DocumentFormValidator<TForm> : AbstractValidator<TForm>
    where TForm : DocumentForm
{
    /// <param name="seriesLength">The tables of documents differ in the length of the series.</param>
    protected DocumentFormValidator(int seriesLength)
    {
        RuleFor(r => r.DocumentType).NotEmpty().MaximumLength(100).WithName("Вид документа");
        RuleFor(r => r.Series).OptionalText(seriesLength, "Серия");
        RuleFor(r => r.Number).OptionalText(50, "Номер");
        RuleFor(r => r.IssuedBy).OptionalText(250, "Кем выдан");
        RuleFor(r => r.Institution).OptionalText(250, "Учебное заведение");
        When(r => r.File is not null, () =>
        {
            RuleFor(r => r.File!.Length).LessThanOrEqualTo(ScanFileRules.MaxScanSize).OverridePropertyName("File")
                .WithMessage("Файл больше 10 МБ");
            RuleFor(r => r.File!.FileName).MaximumLength(ScanFileRules.MaxNameLength).OverridePropertyName("File")
                .WithName("Имя файла");
        });
    }
}
