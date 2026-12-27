using FluentValidation;
using UniversityManagement.Api.DTOs.Information;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Validators.Information;

public class AnnouncementRequestValidator : AbstractValidator<AnnouncementRequest>
{
    public AnnouncementRequestValidator()
    {
        RuleFor(r => r.Title).RequiredText(200, "Заголовок");
        RuleFor(r => r.Text).RequiredText(10_000, "Текст");
    }
}
