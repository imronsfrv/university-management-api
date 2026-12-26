using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Attendances;

public class AttendanceQuery : AttendanceFilter
{
    public AttendanceStatus? Status { get; set; }
}
