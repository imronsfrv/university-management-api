namespace university_schedule_api.Entities;

public class TeacherDocument
{
    public int Id { get; set; }
    public int TeacherId { get; set; }
    public string DocumentType { get; set; } = null!;
    public string? Series { get; set; }
    public string? Number { get; set; }
    public DateOnly? IssuedOn { get; set; }
    public string? IssuedBy { get; set; }
    public int? EducationTypeId { get; set; }
    public string? Institution { get; set; }

    public EducationType? EducationType { get; set; }
    public Teacher Teacher { get; set; } = null!;
}
