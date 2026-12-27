using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Services.Curricula;

namespace UniversityManagement.Api.Controllers.Curricula;

[ApiController]
[Route("api/v1/Helper")]
[Authorize]
public class LoadTypesController : ControllerBase
{
    [HttpGet("load-type")]
    public ActionResult<IReadOnlyList<LoadTypeDto>> GetLoadTypes() => Ok(LoadTypes.All);
}
