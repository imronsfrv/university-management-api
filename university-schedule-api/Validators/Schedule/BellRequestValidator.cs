using FluentValidation;
using university_schedule_api.DTOs.Schedule;

namespace university_schedule_api.Validators.Schedule;

public class BellRequestValidator : AbstractValidator<BellRequest>
{
    public BellRequestValidator()
    {
        RuleFor(r => r.PairNumber).InclusiveBetween((byte)1, (byte)8).WithName("Номер пары");
        RuleFor(r => r.EndTime).GreaterThan(r => r.StartTime)
            .WithMessage("Время окончания должно быть позже времени начала");
    }
}
