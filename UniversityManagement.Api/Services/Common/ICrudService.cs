using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.Services.Common;

public interface ICrudService<TDto, in TQuery, in TRequest> : IReadService<TDto, TQuery> where TQuery : PageRequest
{
    Task<TDto> CreateAsync(TRequest request, CancellationToken cancellationToken);
    Task<TDto> UpdateAsync(int id, TRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
