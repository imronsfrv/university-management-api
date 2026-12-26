using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using university_schedule_api.DTOs.Structure;
using university_schedule_api.Services.Structure;

namespace university_schedule_api.Controllers.Structure;

[ApiController]
[Route("api/v1/Helper")]
[Authorize]
public class StudyFormsController : ControllerBase
{
    [HttpGet("study-form")]
    public ActionResult<IReadOnlyList<StudyFormDto>> GetStudyForms() => Ok(StudyForms.All);
}
