using Microsoft.AspNetCore.Mvc;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Grading;
using university_schedule_api.Services.Grading;

namespace university_schedule_api.Controllers.Grading;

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
