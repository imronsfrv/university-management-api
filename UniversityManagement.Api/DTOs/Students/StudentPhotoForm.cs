namespace UniversityManagement.Api.DTOs.Students;

/// <summary>Sent as multipart/form-data.</summary>
public class StudentPhotoForm
{
    public IFormFile? File { get; set; }
}
