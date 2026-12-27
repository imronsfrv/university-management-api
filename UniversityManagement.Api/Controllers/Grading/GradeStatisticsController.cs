using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Services.Grading;

namespace UniversityManagement.Api.Controllers.Grading;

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
