using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Services.Curricula;

namespace UniversityManagement.Api.Controllers.Curricula;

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
