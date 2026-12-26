namespace university_schedule_api.DTOs.Students;

/// <summary>Sent as multipart/form-data.</summary>
public class StudentPhotoForm
{
    public IFormFile? File { get; set; }
}
