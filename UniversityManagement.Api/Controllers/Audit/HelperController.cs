using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Audit;
using UniversityManagement.Api.Services.Audit;

namespace UniversityManagement.Api.Controllers.Audit;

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
