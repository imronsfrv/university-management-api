using Microsoft.AspNetCore.Mvc;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Curricula;
using university_schedule_api.Services.Curricula;

namespace university_schedule_api.Controllers.Curricula;

[ApiController]
[Route("api/v1/[controller]")]
public class TeachingLoadController(TeachingLoadService service) : ControllerBase
{
    [RequirePermission(PermissionNames.AssignmentsRead, scoped: true)]
    [HttpGet]
    public async Task<ActionResult<PagedResult<TeachingLoadDto>>> GetPage(
        [FromQuery] TeachingLoadQuery request, CancellationToken cancellationToken) =>
        await service.GetPageAsync(request, cancellationToken);
}
