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

/// <summary>The attendance of a week, a month, a semester or any days.</summary>
[Route("api/v1/reports")]
public class AttendanceReportsController(
    AttendanceReportService reports, DocumentExporter exporter)
    : ExportController(exporter)
{
    [RequirePermission(PermissionNames.ReportsRead, scoped: true)]
    [HttpGet("attendance/students")]
    public async Task<ActionResult<AttendanceReportDto>> Students(
        [FromQuery] AttendanceReportQuery query, CancellationToken cancellationToken) =>
        await reports.ByStudentAsync(query, cancellationToken);

    [RequirePermission(PermissionNames.ReportsRead, scoped: true)]
    [HttpGet("attendance/students/export")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/octet-stream")]
    public async Task<IActionResult> ExportStudents(
        [FromQuery] AttendanceReportQuery query,
        [FromQuery, BindRequired] ExportFormat format,
        CancellationToken cancellationToken) =>
        FileOf(AttendanceDocument.OfStudents(await reports.ByStudentAsync(query, cancellationToken)), format);

    [RequirePermission(PermissionNames.ReportsRead, scoped: true)]
    [HttpGet("attendance/groups")]
    public async Task<ActionResult<AttendanceReportDto>> Groups(
        [FromQuery] AttendanceReportQuery query, CancellationToken cancellationToken) =>
        await reports.ByGroupAsync(query, cancellationToken);

    [RequirePermission(PermissionNames.ReportsRead, scoped: true)]
    [HttpGet("attendance/groups/export")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/octet-stream")]
    public async Task<IActionResult> ExportGroups(
        [FromQuery] AttendanceReportQuery query,
        [FromQuery, BindRequired] ExportFormat format,
        CancellationToken cancellationToken) =>
        FileOf(AttendanceDocument.OfGroups(await reports.ByGroupAsync(query, cancellationToken)), format);
}
