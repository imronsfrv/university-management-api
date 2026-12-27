using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Entities.Curricula;

public class Curriculum : BaseEntity
{
    public string Name { get; set; } = null!;
    public int SpecialtyId { get; set; }
    public short AdmissionYear { get; set; }
    public StudyForm StudyForm { get; set; }

    public Specialty Specialty { get; set; } = null!;
    public ICollection<CurriculumItem> CurriculumItems { get; } = [];
}
