using university_schedule_api.DTOs.Attendances;
using university_schedule_api.Enums;

namespace university_schedule_api.Services.Attendances;

/// <summary>How the interface shows the marks.</summary>
public static class AttendanceOptions
{
    public static IReadOnlyList<AttendanceStatusDto> Statuses { get; } =
    [
        new("Был", AttendanceStatus.Present),
        new("Опоздал", AttendanceStatus.Late),
        new("Не был", AttendanceStatus.Absent),
        new("Уважительная причина", AttendanceStatus.Excused)
    ];
}
