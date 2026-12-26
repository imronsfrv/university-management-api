using FluentValidation;
using university_schedule_api.DTOs.Information;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Validators.Information;

public class AnnouncementRequestValidator : AbstractValidator<AnnouncementRequest>
{
    public AnnouncementRequestValidator()
    {
        RuleFor(r => r.Title).RequiredText(200, "Заголовок");
        RuleFor(r => r.Text).RequiredText(10_000, "Текст");
    }
}
