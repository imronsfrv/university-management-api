using Microsoft.AspNetCore.Mvc;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.DTOs.Audit;
using university_schedule_api.Services.Audit;

namespace university_schedule_api.Controllers.Audit;

/// <summary>Short lists the interface needs next to the audit log.</summary>
[ApiController]
[Route("api/v1/[controller]")]
[RequirePermission(PermissionNames.AuditRead)]
public class HelperController : ControllerBase
{
    [HttpGet("audit-operation-type")]
    public ActionResult<IReadOnlyList<AuditOperationTypeDto>> GetOperationTypes() =>
        Ok(AuditOperationTypes.All);

    [HttpGet("audit-operation-type-by-id/{id:int}")]
    public ActionResult<AuditOperationTypeDto> GetOperationType(int id) => AuditOperationTypes.ById(id);
}
