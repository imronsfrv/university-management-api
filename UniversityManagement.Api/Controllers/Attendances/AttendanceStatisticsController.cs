using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Services.Attendances;

namespace UniversityManagement.Api.Controllers.Attendances;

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
