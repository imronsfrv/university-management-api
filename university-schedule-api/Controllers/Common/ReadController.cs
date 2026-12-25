using Microsoft.AspNetCore.Mvc;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Controllers.Common;

/// <summary>GET list and GET by id. No permission checks yet: add them before the first real controller.</summary>
[ApiController]
[Route("api/v1/[controller]")]
public abstract class ReadController<TDto, TQuery>(IReadService<TDto, TQuery> service) : ControllerBase
    where TQuery : PageRequest
{
    [HttpGet]
    public virtual async Task<ActionResult<PagedResult<TDto>>> GetPage(
        [FromQuery] TQuery request, CancellationToken cancellationToken) =>
        await service.GetPageAsync(request, cancellationToken);

    [HttpGet("{id:int}")]
    public virtual async Task<ActionResult<TDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await service.GetByIdAsync(id, cancellationToken));
}
