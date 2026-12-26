using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Grading;
using university_schedule_api.Enums;
using university_schedule_api.Services.Common;
using university_schedule_api.Services.Exports;
using university_schedule_api.Services.Grading;
using university_schedule_api.Services.Reports.Printing;

namespace university_schedule_api.Controllers.Grading;

/// <summary>The statement of an exam, a credit or a coursework.</summary>
[Route("api/v1/assessments/{assessmentId:int}")]
public class StatementsController(
    StatementService statements,
    ICrudService<AssessmentDto, AssessmentQuery, AssessmentRequest> assessments,
    DocumentExporter exporter)
    : ExportController(exporter)
{
    /// <summary>Everything the printed statement shows.</summary>
    [RequirePermission(PermissionNames.GradesRead, scoped: true)]
    [HttpGet("statement")]
    public async Task<ActionResult<StatementDto>> Get(int assessmentId, CancellationToken cancellationToken) =>
        await statements.GetAsync(assessmentId, cancellationToken);

    /// <summary>The statement as a file to print and sign.</summary>
    [RequirePermission(PermissionNames.GradesRead, scoped: true)]
    [HttpGet("statement/export")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/octet-stream")]
    public async Task<IActionResult> Export(
        int assessmentId, [FromQuery, BindRequired] ExportFormat format, CancellationToken cancellationToken) =>
        FileOf(StatementDocument.Of(await statements.GetAsync(assessmentId, cancellationToken)), format);

    /// <summary>After this the results cannot be changed. Everybody on the list must have one.</summary>
    [RequirePermission(PermissionNames.GradesManage, scoped: true)]
    [HttpPost("close")]
    public async Task<ActionResult<AssessmentDto>> Close(int assessmentId, CancellationToken cancellationToken)
    {
        await statements.CloseAsync(assessmentId, cancellationToken);
        return await assessments.GetByIdAsync(assessmentId, cancellationToken);
    }

    [RequirePermission(PermissionNames.GradesReopen)]
    [HttpPost("reopen")]
    public async Task<ActionResult<AssessmentDto>> Reopen(int assessmentId, CancellationToken cancellationToken)
    {
        await statements.ReopenAsync(assessmentId, cancellationToken);
        return await assessments.GetByIdAsync(assessmentId, cancellationToken);
    }

    /// <summary>A new assessment for those who have not passed, with the next attempt number.</summary>
    [RequirePermission(PermissionNames.GradesManage, scoped: true)]
    [HttpPost("retakes")]
    public async Task<ActionResult<AssessmentDto>> Retake(
        int assessmentId, RetakeRequest request, CancellationToken cancellationToken)
    {
        var id = await statements.RetakeAsync(assessmentId, request, cancellationToken);
        var created = await assessments.GetByIdAsync(id, cancellationToken);
        return CreatedAtAction(nameof(AssessmentsController.GetById), "Assessments", new { id }, created);
    }
}
