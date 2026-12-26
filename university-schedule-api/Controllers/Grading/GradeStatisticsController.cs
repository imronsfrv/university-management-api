using Microsoft.AspNetCore.Mvc;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Grading;
using university_schedule_api.Services.Grading;

namespace university_schedule_api.Controllers.Grading;

[ApiController]
[Route("api/v1/[controller]")]
public class GradeStatisticsController(GradeStatisticsService statistics) : ControllerBase
{
    [RequirePermission(PermissionNames.GradesRead, scoped: true)]
    [HttpGet("students")]
    public async Task<ActionResult<PagedResult<GradeStatisticsDto>>> Students(
        [FromQuery] GradeFilter request, CancellationToken cancellationToken) =>
        await statistics.ByStudentAsync(request, cancellationToken);

    [RequirePermission(PermissionNames.GradesRead, scoped: true)]
    [HttpGet("groups")]
    public async Task<ActionResult<PagedResult<GradeStatisticsDto>>> Groups(
        [FromQuery] GradeFilter request, CancellationToken cancellationToken) =>
        await statistics.ByGroupAsync(request, cancellationToken);

    [RequirePermission(PermissionNames.GradesRead, scoped: true)]
    [HttpGet("subjects")]
    public async Task<ActionResult<PagedResult<GradeStatisticsDto>>> Subjects(
        [FromQuery] GradeFilter request, CancellationToken cancellationToken) =>
        await statistics.BySubjectAsync(request, cancellationToken);
}
