using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.Services.Common;

public interface IReadService<TDto, in TQuery> where TQuery : PageRequest
{
    Task<PagedResult<TDto>> GetPageAsync(TQuery request, CancellationToken cancellationToken);
    Task<TDto> GetByIdAsync(int id, CancellationToken cancellationToken);
}
