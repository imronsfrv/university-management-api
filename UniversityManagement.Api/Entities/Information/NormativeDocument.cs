using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Entities.Common;

namespace UniversityManagement.Api.Entities.Information;

public class NormativeDocument : BaseEntity
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string FileName { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public int Size { get; set; }

    [AuditMasked]
    public byte[] Content { get; set; } = null!;
}
