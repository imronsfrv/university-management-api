using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Grading;

namespace UniversityManagement.Api.Controllers.Grading;

[ResourcePermissions(PermissionNames.GradesRead, PermissionNames.GradesManage, Scoped = true)]
public class AssessmentsController(ICrudService<AssessmentDto, AssessmentQuery, AssessmentRequest> service)
    : CrudController<AssessmentDto, AssessmentQuery, AssessmentRequest>(service)
{
    [Authorize]
    [HttpGet("kinds")]
    public ActionResult<IReadOnlyList<AssessmentKindDto>> Kinds() => Ok(AssessmentKinds.All);
}
