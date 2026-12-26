using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Curricula;
using university_schedule_api.Entities.Grading;

namespace university_schedule_api.Entities.Dictionaries;

public class ControlForm : NamedEntity
{
    public bool IsPassFail { get; set; }

    public ICollection<Assessment> Assessments { get; } = [];
    public ICollection<CurriculumItem> CurriculumItems { get; } = [];
}
