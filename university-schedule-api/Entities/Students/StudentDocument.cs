using university_schedule_api.Attributes;
using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Entities.Students;

public class StudentDocument : BaseEntity
{
    public int StudentId { get; set; }
    public string DocumentType { get; set; } = null!;
    public string? Series { get; set; }
    public string? Number { get; set; }
    public DateOnly? IssuedOn { get; set; }
    public string? IssuedBy { get; set; }
    public int? EducationTypeId { get; set; }
    public string? Institution { get; set; }

    // The scan of the document: all four are filled in or none of them.
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public int? Size { get; set; }

    [AuditMasked]
    public byte[]? Content { get; set; }

    public EducationType? EducationType { get; set; }
    public Student Student { get; set; } = null!;
}
