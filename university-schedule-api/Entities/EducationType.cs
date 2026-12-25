namespace university_schedule_api.Entities;

public class EducationType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<TeacherDocument> TeacherDocuments { get; } = [];
    public ICollection<StudentDocument> StudentDocuments { get; } = [];
}
