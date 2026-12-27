using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Services.Structure;

namespace UniversityManagement.Api.Controllers.Structure;

[ApiController]
[Route("api/v1/Helper")]
[Authorize]
public class StudyFormsController : ControllerBase
{
    [HttpGet("study-form")]
    public ActionResult<IReadOnlyList<StudyFormDto>> GetStudyForms() => Ok(StudyForms.All);
}
