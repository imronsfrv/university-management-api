using Microsoft.AspNetCore.Mvc;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.DTOs.Grading;
using university_schedule_api.Services.Grading;

namespace university_schedule_api.Controllers.Grading;

[ApiController]
[Route("api/v1/assessments/{assessmentId:int}/grades")]
public class AssessmentGradesController(GradeSheetService sheets) : ControllerBase
{
    [RequirePermission(PermissionNames.GradesRead, scoped: true)]
    [HttpGet]
    public async Task<ActionResult<GradeSheetDto>> Get(int assessmentId, CancellationToken cancellationToken) =>
        await sheets.GetAsync(assessmentId, cancellationToken);

    [RequirePermission(PermissionNames.GradesManage, scoped: true)]
    [HttpPut]
    public async Task<ActionResult<GradeSheetDto>> Save(
        int assessmentId, GradeSheetRequest request, CancellationToken cancellationToken) =>
        await sheets.SaveAsync(assessmentId, request, cancellationToken);
}
