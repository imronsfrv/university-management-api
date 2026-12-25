using Microsoft.AspNetCore.Mvc;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.DTOs.Audit;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Services.Audit;

namespace university_schedule_api.Controllers.Audit;

[ApiController]
[Route("api/v1/[controller]")]
[RequirePermission(PermissionNames.AuditRead)]
public class AuditController(IAuditService audit) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<AuditDto>>> GetPage(
        [FromQuery] AuditQuery query, CancellationToken cancellationToken) =>
        await audit.GetPageAsync(query, cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuditDto>> GetById(int id, CancellationToken cancellationToken) =>
        await audit.GetByIdAsync(id, cancellationToken);
}
