using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Services.Grading;

namespace UniversityManagement.Api.Controllers.Grading;

[ApiController]
[Route("api/v1/[controller]")]
public class AcademicDebtsController(AcademicDebtService debts) : ControllerBase
{
    [RequirePermission(PermissionNames.GradesRead, scoped: true)]
    [HttpGet]
    public async Task<ActionResult<PagedResult<AcademicDebtDto>>> GetPage(
        [FromQuery] AcademicDebtQuery request, CancellationToken cancellationToken) =>
        await debts.GetPageAsync(request, cancellationToken);
}
