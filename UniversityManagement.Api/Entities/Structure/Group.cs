using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Entities.Dictionaries;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Entities.Structure;

public class Group : NamedEntity
{
    public int SpecialtyId { get; set; }
    public int EducationTypeId { get; set; }
    public StudyForm StudyForm { get; set; }
    public byte Course { get; set; }
    public short? AdmissionYear { get; set; }

    public Specialty Specialty { get; set; } = null!;
    public EducationType EducationType { get; set; } = null!;
    public ICollection<TeachingAssignment> TeachingAssignments { get; } = [];
    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
    public ICollection<Enrollment> Enrollments { get; } = [];
    public ICollection<StudentMovement> StudentMovements { get; } = [];

    /// <summary>Orders that moved students out of this group.</summary>
    public ICollection<StudentMovement> StudentMovementsFrom { get; } = [];
}
