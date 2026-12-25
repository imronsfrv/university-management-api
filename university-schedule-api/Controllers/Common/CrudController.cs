using Microsoft.AspNetCore.Mvc;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Controllers.Common;

/// <summary>Adds POST, PUT and DELETE to <see cref="ReadController{TDto,TQuery}"/>.</summary>
public abstract class CrudController<TDto, TQuery, TRequest>(ICrudService<TDto, TQuery, TRequest> service)
    : ReadController<TDto, TQuery>(service)
    where TDto : IDto
    where TQuery : PageRequest
{
    [HttpPost]
    public virtual async Task<ActionResult<TDto>> Create(TRequest request, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public virtual async Task<ActionResult<TDto>> Update(int id, TRequest request, CancellationToken cancellationToken) =>
        Ok(await service.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:int}")]
    public virtual async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
