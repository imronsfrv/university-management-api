using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Services.Grading;

namespace UniversityManagement.Api.Controllers.Grading;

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
