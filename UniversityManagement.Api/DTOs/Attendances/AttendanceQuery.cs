using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Attendances;

public class AttendanceQuery : AttendanceFilter
{
    public AttendanceStatus? Status { get; set; }
}
