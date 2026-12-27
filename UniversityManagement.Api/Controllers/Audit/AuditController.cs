using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Audit;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Services.Audit;

namespace UniversityManagement.Api.Controllers.Audit;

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
