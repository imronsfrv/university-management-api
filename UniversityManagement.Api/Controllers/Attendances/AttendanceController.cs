using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.Services.Attendances;

namespace UniversityManagement.Api.Controllers.Attendances;

/// <summary>The marks are only read here; they are changed by pair.</summary>
[ResourcePermissions(PermissionNames.AttendanceRead, Scoped = true)]
public class AttendanceController(AttendanceService marks)
    : ReadController<AttendanceDto, AttendanceQuery>(marks)
{
    [Authorize]
    [HttpGet("statuses")]
    public ActionResult<IReadOnlyList<AttendanceStatusDto>> Statuses() => Ok(AttendanceOptions.Statuses);
}
