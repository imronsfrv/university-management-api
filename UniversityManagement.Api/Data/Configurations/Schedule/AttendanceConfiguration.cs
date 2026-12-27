using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Schedule;

namespace UniversityManagement.Api.Data.Configurations.Schedule;

public class AttendanceConfiguration : BaseEntityConfiguration<Attendance>
{
    protected override string TableName => "Посещаемость";

    protected override void ConfigureEntity(EntityTypeBuilder<Attendance> builder)
    {
        builder.Property(e => e.LessonId).HasColumnName("КодЗанятия");
        builder.Property(e => e.StudentId).HasColumnName("КодСтудента");
        builder.Property(e => e.Status).HasColumnName("Статус").HasMaxLength(10).HasConversion<string>();
        builder.Property(e => e.Reason).HasColumnName("Причина").HasMaxLength(250);

        builder.HasIndex(e => new { e.LessonId, e.StudentId }).IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.Lesson).WithMany(e => e.Attendances)
            .HasForeignKey(e => e.LessonId);

        builder.HasOne(e => e.Student).WithMany(e => e.Attendances)
            .HasForeignKey(e => e.StudentId);
    }
}
