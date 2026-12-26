using Microsoft.AspNetCore.Mvc;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.DTOs.Attendances;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Services.Attendances;

namespace university_schedule_api.Controllers.Attendances;

[ApiController]
[Route("api/v1/[controller]")]
public class AttendanceStatisticsController(AttendanceStatisticsService statistics) : ControllerBase
{
    [RequirePermission(PermissionNames.AttendanceRead, scoped: true)]
    [HttpGet("students")]
    public async Task<ActionResult<PagedResult<AttendanceStatisticsDto>>> Students(
        [FromQuery] AttendanceFilter request, CancellationToken cancellationToken) =>
        await statistics.ByStudentAsync(request, cancellationToken);

    [RequirePermission(PermissionNames.AttendanceRead, scoped: true)]
    [HttpGet("groups")]
    public async Task<ActionResult<PagedResult<AttendanceStatisticsDto>>> Groups(
        [FromQuery] AttendanceFilter request, CancellationToken cancellationToken) =>
        await statistics.ByGroupAsync(request, cancellationToken);

    [RequirePermission(PermissionNames.AttendanceRead, scoped: true)]
    [HttpGet("subjects")]
    public async Task<ActionResult<PagedResult<AttendanceStatisticsDto>>> Subjects(
        [FromQuery] AttendanceFilter request, CancellationToken cancellationToken) =>
        await statistics.BySubjectAsync(request, cancellationToken);
}
