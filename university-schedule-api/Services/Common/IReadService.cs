using university_schedule_api.DTOs.Common;

namespace university_schedule_api.Services.Common;

public interface IReadService<TDto, in TQuery> where TQuery : PageRequest
{
    Task<PagedResult<TDto>> GetPageAsync(TQuery request, CancellationToken cancellationToken);
    Task<TDto> GetByIdAsync(int id, CancellationToken cancellationToken);
}
