using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Reports;
using university_schedule_api.Enums;
using university_schedule_api.Services.Exports;
using university_schedule_api.Services.Reports;
using university_schedule_api.Services.Reports.Printing;

namespace university_schedule_api.Controllers.Reports;

/// <summary>The final results of groups in one semester.</summary>
[Route("api/v1/reports")]
public class GradeReportsController(
    GroupResultsReportService results, GroupGradesReportService grades, DocumentExporter exporter)
    : ExportController(exporter)
{
    [RequirePermission(PermissionNames.ReportsRead, scoped: true)]
    [HttpGet("groupResults")]
    public async Task<ActionResult<GroupResultsDto>> GroupResults(
        [FromQuery] GroupResultsQuery query, CancellationToken cancellationToken) =>
        await results.GetAsync(query, cancellationToken);

    [RequirePermission(PermissionNames.ReportsRead, scoped: true)]
    [HttpGet("groupResults/export")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/octet-stream")]
    public async Task<IActionResult> ExportGroupResults(
        [FromQuery] GroupResultsQuery query,
        [FromQuery, BindRequired] ExportFormat format,
        CancellationToken cancellationToken) =>
        FileOf(GroupResultsDocument.Of(await results.GetAsync(query, cancellationToken)), format);

    [RequirePermission(PermissionNames.ReportsRead, scoped: true)]
    [HttpGet("groupGrades")]
    public async Task<ActionResult<GroupGradesDto>> GroupGrades(
        [FromQuery] GroupGradesQuery query, CancellationToken cancellationToken) =>
        await grades.GetAsync(query, cancellationToken);

    [RequirePermission(PermissionNames.ReportsRead, scoped: true)]
    [HttpGet("groupGrades/export")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/octet-stream")]
    public async Task<IActionResult> ExportGroupGrades(
        [FromQuery] GroupGradesQuery query,
        [FromQuery, BindRequired] ExportFormat format,
        CancellationToken cancellationToken) =>
        FileOf(GroupGradesDocument.Of(await grades.GetAsync(query, cancellationToken)), format);
}
