using UniversityManagement.Api.DTOs.Audit;
using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.Services.Audit;

public interface IAuditService
{
    Task<PagedResult<AuditDto>> GetPageAsync(AuditQuery query, CancellationToken cancellationToken);
    Task<AuditDto> GetByIdAsync(int id, CancellationToken cancellationToken);
}
