using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Exports;
using UniversityManagement.Api.Services.Reports;
using UniversityManagement.Api.Services.Reports.Printing;

namespace UniversityManagement.Api.Controllers.Reports;

/// <summary>The load of teachers, the number of students and the use of classrooms.</summary>
[Route("api/v1/reports")]
public class UniversityReportsController(
    TeachingLoadReportService loads,
    ContingentReportService contingents,
    ClassroomLoadReportService classrooms,
    DocumentExporter exporter)
    : ExportController(exporter)
{
    [RequirePermission(PermissionNames.ReportsRead, scoped: true)]
    [HttpGet("teachingLoad")]
    public async Task<ActionResult<TeachingLoadReportDto>> TeachingLoad(
        [FromQuery] TeachingLoadReportQuery query, CancellationToken cancellationToken) =>
        await loads.GetAsync(query, cancellationToken);

    [RequirePermission(PermissionNames.ReportsRead, scoped: true)]
    [HttpGet("teachingLoad/export")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/octet-stream")]
    public async Task<IActionResult> ExportTeachingLoad(
        [FromQuery] TeachingLoadReportQuery query,
        [FromQuery, BindRequired] ExportFormat format,
        CancellationToken cancellationToken) =>
        FileOf(TeachingLoadDocument.Of(await loads.GetAsync(query, cancellationToken)), format);

    [RequirePermission(PermissionNames.ReportsRead, scoped: true)]
    [HttpGet("contingent")]
    public async Task<ActionResult<ContingentDto>> Contingent(
        [FromQuery] ContingentQuery query, CancellationToken cancellationToken) =>
        await contingents.GetAsync(query, cancellationToken);

    [RequirePermission(PermissionNames.ReportsRead, scoped: true)]
    [HttpGet("contingent/export")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/octet-stream")]
    public async Task<IActionResult> ExportContingent(
        [FromQuery] ContingentQuery query,
        [FromQuery, BindRequired] ExportFormat format,
        CancellationToken cancellationToken) =>
        FileOf(ContingentDocument.Of(await contingents.GetAsync(query, cancellationToken)), format);

    [RequirePermission(PermissionNames.ReportsRead, scoped: true)]
    [HttpGet("classroomLoad")]
    public async Task<ActionResult<ClassroomLoadDto>> ClassroomLoad(
        [FromQuery] ClassroomLoadQuery query, CancellationToken cancellationToken) =>
        await classrooms.GetAsync(query, cancellationToken);

    [RequirePermission(PermissionNames.ReportsRead, scoped: true)]
    [HttpGet("classroomLoad/export")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/octet-stream")]
    public async Task<IActionResult> ExportClassroomLoad(
        [FromQuery] ClassroomLoadQuery query,
        [FromQuery, BindRequired] ExportFormat format,
        CancellationToken cancellationToken) =>
        FileOf(ClassroomLoadDocument.Of(await classrooms.GetAsync(query, cancellationToken)), format);
}
