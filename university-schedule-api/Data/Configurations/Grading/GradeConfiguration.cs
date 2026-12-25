using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Grading;

namespace university_schedule_api.Data.Configurations.Grading;

public class GradeConfiguration : BaseEntityConfiguration<Grade>
{
    protected override string TableName => "Оценки";

    protected override void ConfigureEntity(EntityTypeBuilder<Grade> builder)
    {
        builder.Property(e => e.AssessmentId).HasColumnName("КодМероприятия");
        builder.Property(e => e.StudentId).HasColumnName("КодСтудента");
        builder.Property(e => e.Attempt).HasColumnName("Попытка").HasDefaultValue((byte)1);
        builder.Property(e => e.Score).HasColumnName("Оценка");
        builder.Property(e => e.IsPassed).HasColumnName("Зачтено");
        builder.Property(e => e.IsAbsent).HasColumnName("Неявка");
        builder.Property(e => e.TeacherId).HasColumnName("КодПреподавателя");
        builder.Property(e => e.GradedOn).HasColumnName("ДатаВыставления");

        builder.HasIndex(e => new { e.AssessmentId, e.StudentId, e.Attempt }).IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.Assessment).WithMany(e => e.Grades)
            .HasForeignKey(e => e.AssessmentId);

        builder.HasOne(e => e.Teacher).WithMany(e => e.Grades)
            .HasForeignKey(e => e.TeacherId);

        builder.HasOne(e => e.Student).WithMany(e => e.Grades)
            .HasForeignKey(e => e.StudentId);
    }
}
