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

/// <summary>The results of one student; a student opens only their own.</summary>
[Route("api/v1/reports")]
public class StudentReportsController(
    RecordBookService recordBooks, GradeCardService gradeCards, DocumentExporter exporter)
    : ExportController(exporter)
{
    [RequireAnyPermission(PermissionNames.ReportsRead, PermissionNames.GradesRead)]
    [HttpGet("students/{id:int}/recordBook")]
    public async Task<ActionResult<RecordBookDto>> RecordBook(
        int id, CancellationToken cancellationToken) =>
        await recordBooks.GetAsync(id, cancellationToken);

    [RequireAnyPermission(PermissionNames.ReportsRead, PermissionNames.GradesRead)]
    [HttpGet("students/{id:int}/recordBook/export")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/octet-stream")]
    public async Task<IActionResult> ExportRecordBook(
        int id,
        [FromQuery, BindRequired] ExportFormat format,
        CancellationToken cancellationToken) =>
        FileOf(RecordBookDocument.Of(await recordBooks.GetAsync(id, cancellationToken)), format);

    [RequireAnyPermission(PermissionNames.ReportsRead, PermissionNames.GradesRead)]
    [HttpGet("students/{id:int}/gradeCard")]
    public async Task<ActionResult<GradeCardDto>> GradeCard(
        int id, CancellationToken cancellationToken) =>
        await gradeCards.GetAsync(id, cancellationToken);

    [RequireAnyPermission(PermissionNames.ReportsRead, PermissionNames.GradesRead)]
    [HttpGet("students/{id:int}/gradeCard/export")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/octet-stream")]
    public async Task<IActionResult> ExportGradeCard(
        int id,
        [FromQuery, BindRequired] ExportFormat format,
        CancellationToken cancellationToken) =>
        FileOf(GradeCardDocument.Of(await gradeCards.GetAsync(id, cancellationToken)), format);
}
