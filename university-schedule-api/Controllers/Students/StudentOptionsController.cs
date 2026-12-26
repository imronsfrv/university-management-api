using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using university_schedule_api.DTOs.Students;
using university_schedule_api.Services.Students;

namespace university_schedule_api.Controllers.Students;

[ApiController]
[Route("api/v1/Helper")]
[Authorize]
public class StudentOptionsController : ControllerBase
{
    [HttpGet("gender")]
    public ActionResult<IReadOnlyList<GenderDto>> GetGenders() => Ok(StudentOptions.Genders);

    [HttpGet("student-movement-type")]
    public ActionResult<IReadOnlyList<StudentMovementTypeDto>> GetMovementTypes() =>
        Ok(StudentOptions.MovementTypes);
}
