using university_schedule_api.DTOs.Common;

namespace university_schedule_api.Services.Common;

public interface ICrudService<TDto, in TQuery, in TRequest> : IReadService<TDto, TQuery> where TQuery : PageRequest
{
    Task<TDto> CreateAsync(TRequest request, CancellationToken cancellationToken);
    Task<TDto> UpdateAsync(int id, TRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
