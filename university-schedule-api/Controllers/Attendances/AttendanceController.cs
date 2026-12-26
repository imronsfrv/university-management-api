using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Attendances;
using university_schedule_api.Services.Attendances;

namespace university_schedule_api.Controllers.Attendances;

/// <summary>The marks are only read here; they are changed by pair.</summary>
[ResourcePermissions(PermissionNames.AttendanceRead, Scoped = true)]
public class AttendanceController(AttendanceService marks)
    : ReadController<AttendanceDto, AttendanceQuery>(marks)
{
    [Authorize]
    [HttpGet("statuses")]
    public ActionResult<IReadOnlyList<AttendanceStatusDto>> Statuses() => Ok(AttendanceOptions.Statuses);
}
