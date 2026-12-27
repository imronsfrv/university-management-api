using UniversityManagement.Api.Attributes;

namespace UniversityManagement.Api.Entities.Common;

/// <summary>A document of a person with its optional scan.</summary>
public abstract class ScannedDocument : BaseEntity
{
    public string DocumentType { get; set; } = null!;
    public string? Series { get; set; }
    public string? Number { get; set; }
    public DateOnly? IssuedOn { get; set; }
    public string? IssuedBy { get; set; }
    public int? EducationTypeId { get; set; }
    public string? Institution { get; set; }

    // The scan: all four are filled in or none of them.
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public int? Size { get; set; }

    [AuditMasked]
    public byte[]? Content { get; set; }
}
