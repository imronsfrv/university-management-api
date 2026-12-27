using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Schedule;

namespace UniversityManagement.Api.Data.Configurations.Schedule;

public class ScheduleEntryConfiguration : BaseEntityConfiguration<ScheduleEntry>
{
    protected override string TableName => "РасписаниеЗанятий";

    protected override void ConfigureEntity(EntityTypeBuilder<ScheduleEntry> builder)
    {
        builder.Property(e => e.Week).HasColumnName("Неделя");
        builder.Property(e => e.Date).HasColumnName("Дата");
        builder.Property(e => e.PairNumber).HasColumnName("Пара");
        builder.Property(e => e.GroupId).HasColumnName("КодГруппы");
        builder.Property(e => e.TeacherId).HasColumnName("КодПреподавателя");
        builder.Property(e => e.TeachingAssignmentId).HasColumnName("КодДисциплины");
        builder.Property(e => e.ClassroomId).HasColumnName("КодАудитории");
        builder.Property(e => e.LessonTypeId).HasColumnName("КодВидаЗанятия");
        builder.Property(e => e.Subgroup).HasColumnName("Подгруппа");

        builder.HasIndex(e => new { e.GroupId, e.Date, e.PairNumber, e.Subgroup }).IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.Classroom).WithMany(e => e.ScheduleEntries)
            .HasForeignKey(e => e.ClassroomId);

        builder.HasOne(e => e.LessonType).WithMany(e => e.ScheduleEntries)
            .HasForeignKey(e => e.LessonTypeId);

        builder.HasOne(e => e.Group).WithMany(e => e.ScheduleEntries)
            .HasForeignKey(e => e.GroupId);

        builder.HasOne(e => e.TeachingAssignment).WithMany(e => e.ScheduleEntries)
            .HasForeignKey(e => e.TeachingAssignmentId);

        builder.HasOne(e => e.Teacher).WithMany(e => e.ScheduleEntries)
            .HasForeignKey(e => e.TeacherId);
    }
}
