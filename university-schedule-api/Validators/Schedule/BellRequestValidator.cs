using FluentValidation;
using university_schedule_api.DTOs.Schedule;

namespace university_schedule_api.Validators.Schedule;

public class BellRequestValidator : AbstractValidator<BellRequest>
{
    public BellRequestValidator()
    {
        RuleFor(r => r.PairNumber).PairNumber("Номер пары");
        RuleFor(r => r.EndTime).GreaterThan(r => r.StartTime)
            .WithMessage("Время окончания должно быть позже времени начала");
    }
}
