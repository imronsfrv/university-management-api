using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using university_schedule_api.DTOs.Curricula;
using university_schedule_api.Services.Curricula;

namespace university_schedule_api.Controllers.Curricula;

[ApiController]
[Route("api/v1/Helper")]
[Authorize]
public class LoadTypesController : ControllerBase
{
    [HttpGet("load-type")]
    public ActionResult<IReadOnlyList<LoadTypeDto>> GetLoadTypes() => Ok(LoadTypes.All);
}
