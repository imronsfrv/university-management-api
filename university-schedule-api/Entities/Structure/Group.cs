using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Curricula;
using university_schedule_api.Entities.Schedule;
using university_schedule_api.Entities.Students;

namespace university_schedule_api.Entities.Structure;

public class Group : BaseEntity
{
    public string Name { get; set; } = null!;
    public int SpecialtyId { get; set; }
    public byte Course { get; set; }
    public short? AdmissionYear { get; set; }

    public Specialty Specialty { get; set; } = null!;
    public ICollection<TeachingAssignment> TeachingAssignments { get; } = [];
    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
    public ICollection<Enrollment> Enrollments { get; } = [];
}
