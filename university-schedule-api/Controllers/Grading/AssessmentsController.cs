using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.Controllers.Common;
using university_schedule_api.DTOs.Grading;
using university_schedule_api.Services.Common;
using university_schedule_api.Services.Grading;

namespace university_schedule_api.Controllers.Grading;

[ResourcePermissions(PermissionNames.GradesRead, PermissionNames.GradesManage, Scoped = true)]
public class AssessmentsController(ICrudService<AssessmentDto, AssessmentQuery, AssessmentRequest> service)
    : CrudController<AssessmentDto, AssessmentQuery, AssessmentRequest>(service)
{
    [Authorize]
    [HttpGet("kinds")]
    public ActionResult<IReadOnlyList<AssessmentKindDto>> Kinds() => Ok(AssessmentKinds.All);
}
