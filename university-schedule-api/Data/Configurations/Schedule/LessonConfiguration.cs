using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Schedule;

namespace university_schedule_api.Data.Configurations.Schedule;

public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.ToTable("Занятия");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.ScheduleEntryId).HasColumnName("КодРасписания");
        builder.Property(e => e.TeacherId).HasColumnName("КодПреподавателя");
        builder.Property(e => e.Topic).HasColumnName("Тема").HasMaxLength(300);

        builder.HasOne(e => e.Teacher).WithMany(e => e.Lessons)
            .HasForeignKey(e => e.TeacherId);

        builder.HasOne(e => e.ScheduleEntry).WithOne(e => e.Lesson)
            .HasForeignKey<Lesson>(e => e.ScheduleEntryId);
    }
}
