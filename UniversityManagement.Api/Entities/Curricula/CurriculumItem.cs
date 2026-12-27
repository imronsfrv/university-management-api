using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Dictionaries;

namespace UniversityManagement.Api.Entities.Curricula;

public class CurriculumItem : BaseEntity
{
    public int CurriculumId { get; set; }
    public int SubjectId { get; set; }
    public byte Semester { get; set; }
    public int ControlFormId { get; set; }
    public short LectureHours { get; set; }
    public short PracticeHours { get; set; }
    public short SeminarHours { get; set; }
    public short LabHours { get; set; }
    public short CreditHours { get; set; }
    public short ConsultationHours { get; set; }
    public short ExamHours { get; set; }
    public short RatingHours { get; set; }
    public short OtherHours { get; set; }
    public short SelfStudyHours { get; set; }
    public bool HasCoursework { get; set; }

    public Subject Subject { get; set; } = null!;
    public Curriculum Curriculum { get; set; } = null!;
    public ControlForm ControlForm { get; set; } = null!;
    public ICollection<TeachingAssignment> TeachingAssignments { get; } = [];
}
