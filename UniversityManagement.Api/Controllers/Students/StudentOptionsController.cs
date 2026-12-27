using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Services.Students;

namespace UniversityManagement.Api.Controllers.Students;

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
