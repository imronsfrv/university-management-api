using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Curricula;

namespace university_schedule_api.Data.Configurations.Curricula;

public class TeachingAssignmentConfiguration : BaseEntityConfiguration<TeachingAssignment>
{
    protected override string TableName => "Дисциплина";

    protected override void ConfigureEntity(EntityTypeBuilder<TeachingAssignment> builder)
    {
        builder.Property(e => e.SubjectId).HasColumnName("КодПредмета");
        builder.Property(e => e.TeacherId).HasColumnName("КодПреподавателя");
        builder.Property(e => e.GroupId).HasColumnName("КодГруппы");
        builder.Property(e => e.PlanSemester).HasColumnName("Семестр");
        builder.Property(e => e.SemesterId).HasColumnName("КодСеместра");

        builder.HasIndex(e => new { e.SubjectId, e.GroupId, e.SemesterId, e.TeacherId }).IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.Group).WithMany(e => e.TeachingAssignments)
            .HasForeignKey(e => e.GroupId);

        builder.HasOne(e => e.Subject).WithMany(e => e.TeachingAssignments)
            .HasForeignKey(e => e.SubjectId);

        builder.HasOne(e => e.Teacher).WithMany(e => e.TeachingAssignments)
            .HasForeignKey(e => e.TeacherId);

        builder.HasOne(e => e.Semester).WithMany(e => e.TeachingAssignments)
            .HasForeignKey(e => e.SemesterId);
    }
}
