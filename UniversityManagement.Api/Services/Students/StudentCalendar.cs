using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Students;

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
