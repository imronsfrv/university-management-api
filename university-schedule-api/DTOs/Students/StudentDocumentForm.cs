namespace university_schedule_api.DTOs.Students;

/// <summary>Sent as multipart/form-data. Without a file an update keeps the current scan.</summary>
public class StudentDocumentForm
{
    public int StudentId { get; set; }
    public string? DocumentType { get; set; }
    public string? Series { get; set; }
    public string? Number { get; set; }
    public DateOnly? IssuedOn { get; set; }
    public string? IssuedBy { get; set; }
    public int? EducationTypeId { get; set; }
    public string? Institution { get; set; }
    public IFormFile? File { get; set; }
}
