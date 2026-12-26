using Microsoft.AspNetCore.Mvc;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.DTOs.Grading;
using university_schedule_api.Services.Common;
using university_schedule_api.Services.Grading;

namespace university_schedule_api.Controllers.Grading;

/// <summary>The statement of an exam, a credit or a coursework.</summary>
[ApiController]
[Route("api/v1/assessments/{assessmentId:int}")]
public class StatementsController(
    StatementService statements, ICrudService<AssessmentDto, AssessmentQuery, AssessmentRequest> assessments)
    : ControllerBase
{
    /// <summary>Everything the printed statement shows.</summary>
    [RequirePermission(PermissionNames.GradesRead, scoped: true)]
    [HttpGet("statement")]
    public async Task<ActionResult<StatementDto>> Get(int assessmentId, CancellationToken cancellationToken) =>
        await statements.GetAsync(assessmentId, cancellationToken);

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
