using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Schedule;

namespace UniversityManagement.Api.Data.Configurations.Schedule;

public class LessonConfiguration : BaseEntityConfiguration<Lesson>
{
    protected override string TableName => "Занятия";

    protected override void ConfigureEntity(EntityTypeBuilder<Lesson> builder)
    {
        builder.Property(e => e.ScheduleEntryId).HasColumnName("КодРасписания");
        builder.Property(e => e.TeacherId).HasColumnName("КодПреподавателя");
        builder.Property(e => e.Topic).HasColumnName("Тема").HasMaxLength(300);

        builder.HasOne(e => e.Teacher).WithMany(e => e.Lessons)
            .HasForeignKey(e => e.TeacherId);

        builder.HasOne(e => e.ScheduleEntry).WithOne(e => e.Lesson)
            .HasForeignKey<Lesson>(e => e.ScheduleEntryId);
    }
}
