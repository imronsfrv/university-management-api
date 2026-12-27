namespace UniversityManagement.Api.DTOs.Information;

/// <summary>Sent as multipart/form-data. Without a file an update keeps the current one.</summary>
public class NormativeDocumentForm
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public IFormFile? File { get; set; }
}
