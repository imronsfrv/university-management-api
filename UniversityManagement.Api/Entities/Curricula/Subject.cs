using UniversityManagement.Api.Entities.Common;

namespace UniversityManagement.Api.Entities.Curricula;

public class Subject : NamedEntity
{
    public ICollection<CurriculumItem> CurriculumItems { get; } = [];
}
