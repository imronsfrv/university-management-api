using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Entities.Grading;

namespace UniversityManagement.Api.Entities.Dictionaries;

public class ControlForm : NamedEntity
{
    public bool IsPassFail { get; set; }

    public ICollection<Assessment> Assessments { get; } = [];
    public ICollection<CurriculumItem> CurriculumItems { get; } = [];
}
