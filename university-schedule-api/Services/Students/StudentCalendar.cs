using university_schedule_api.Services.Common;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Services.Students;

public class StudentCalendar(UniversityCalendar calendar)
{
    /// <summary>An order takes effect as soon as it is entered, so it cannot be dated ahead.</summary>
    public void EnsureNotAhead(DateOnly date)
    {
        if (date > calendar.Today)
        {
            throw FieldError.For("Date", "Дата приказа не может быть в будущем");
        }
    }
}
