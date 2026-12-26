using Microsoft.AspNetCore.Mvc;
using university_schedule_api.Attributes;
using university_schedule_api.Authorization;
using university_schedule_api.DTOs.Reports;
using university_schedule_api.Services.Reports;

namespace university_schedule_api.Controllers.Reports;

[ApiController]
[Route("api/v1/[controller]")]
public class ReportsController(ReportCatalog catalog) : ControllerBase
{
    /// <summary>
    /// The reports the user may open. Each is at <c>reports/{key}</c>, and its file at
    /// <c>reports/{key}/export?format=</c> Xlsx, Csv or Pdf.
    /// </summary>
    [RequireAnyPermission(PermissionNames.ReportsRead, PermissionNames.GradesRead)]
    [HttpGet]
    public async Task<IReadOnlyList<ReportInfoDto>> Get(CancellationToken cancellationToken) =>
        await catalog.GetAsync(cancellationToken);
}
