using FluentValidation;
using university_schedule_api.DTOs.Grading;

namespace university_schedule_api.Validators.Grading;

public class RetakeRequestValidator : AbstractValidator<RetakeRequest>
{
    public RetakeRequestValidator() => RuleFor(r => r.Date).NotEmpty().WithName("Дата");
}
