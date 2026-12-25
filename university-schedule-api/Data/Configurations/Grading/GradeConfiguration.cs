using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Grading;

namespace university_schedule_api.Data.Configurations.Grading;

public class GradeConfiguration : IEntityTypeConfiguration<Grade>
{
    public void Configure(EntityTypeBuilder<Grade> builder)
    {
        builder.ToTable("Оценки");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.AssessmentId).HasColumnName("КодМероприятия");
        builder.Property(e => e.StudentId).HasColumnName("КодСтудента");
        builder.Property(e => e.Attempt).HasColumnName("Попытка").HasDefaultValue((byte)1);
        builder.Property(e => e.Score).HasColumnName("Оценка");
        builder.Property(e => e.IsPassed).HasColumnName("Зачтено");
        builder.Property(e => e.IsAbsent).HasColumnName("Неявка");
        builder.Property(e => e.TeacherId).HasColumnName("КодПреподавателя");
        builder.Property(e => e.GradedOn).HasColumnName("ДатаВыставления");

        builder.HasIndex(e => new { e.AssessmentId, e.StudentId, e.Attempt }).IsUnique();

        builder.HasOne(e => e.Assessment).WithMany(e => e.Grades)
            .HasForeignKey(e => e.AssessmentId);

        builder.HasOne(e => e.Teacher).WithMany(e => e.Grades)
            .HasForeignKey(e => e.TeacherId);

        builder.HasOne(e => e.Student).WithMany(e => e.Grades)
            .HasForeignKey(e => e.StudentId);
    }
}
