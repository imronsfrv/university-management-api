using university_schedule_api.DTOs.Audit;
using university_schedule_api.DTOs.Common;

namespace university_schedule_api.Services.Audit;

public interface IAuditService
{
    Task<PagedResult<AuditDto>> GetPageAsync(AuditQuery query, CancellationToken cancellationToken);
    Task<AuditDto> GetByIdAsync(int id, CancellationToken cancellationToken);
}
