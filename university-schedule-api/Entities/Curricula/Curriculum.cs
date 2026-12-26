using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Structure;
using university_schedule_api.Enums;

namespace university_schedule_api.Entities.Curricula;

public class Curriculum : BaseEntity
{
    public string Name { get; set; } = null!;
    public int SpecialtyId { get; set; }
    public short AdmissionYear { get; set; }
    public StudyForm StudyForm { get; set; }

    public Specialty Specialty { get; set; } = null!;
    public ICollection<CurriculumItem> CurriculumItems { get; } = [];
}
