using FluentValidation;
using UniversityManagement.Api.DTOs.Information;
using UniversityManagement.Api.Services.Information;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Information;

public class NormativeDocumentFormValidator : AbstractValidator<NormativeDocumentForm>
{
    public NormativeDocumentFormValidator()
    {
        RuleFor(r => r.Title).NotEmpty().MaximumLength(200).WithName("Название");
        RuleFor(r => r.Description).OptionalText(1000, "Описание");
        When(r => r.File is not null, () =>
        {
            RuleFor(r => r.File!.Length).GreaterThan(0).OverridePropertyName("File")
                .WithMessage("Файл пустой");
            RuleFor(r => r.File!.Length).LessThanOrEqualTo(DocumentFileRules.MaxSize).OverridePropertyName("File")
                .WithMessage("Файл больше 10 МБ");
            RuleFor(r => r.File!.FileName).MaximumLength(DocumentFileRules.MaxNameLength).OverridePropertyName("File")
                .WithName("Имя файла");
            RuleFor(r => r.File!.FileName).Must(name => DocumentFileRules.ContentTypeOf(name) is not null)
                .OverridePropertyName("File")
                .WithMessage($"Можно загрузить только файлы: {DocumentFileRules.Extensions}");
        });
    }
}
