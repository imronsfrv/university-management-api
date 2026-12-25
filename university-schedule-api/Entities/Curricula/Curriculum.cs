using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Entities.Curricula;

public class Curriculum
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int SpecialtyId { get; set; }
    public short AdmissionYear { get; set; }

    public Specialty Specialty { get; set; } = null!;
    public ICollection<CurriculumItem> CurriculumItems { get; } = [];
}
