using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Grading;

namespace university_schedule_api.Data.Configurations.Grading;

public class AssessmentConfiguration : IEntityTypeConfiguration<Assessment>
{
    public void Configure(EntityTypeBuilder<Assessment> builder)
    {
        builder.ToTable("КонтрольныеМероприятия");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.TeachingAssignmentId).HasColumnName("КодДисциплины");
        builder.Property(e => e.ControlFormId).HasColumnName("КодФормыКонтроля");
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(200);
        builder.Property(e => e.Date).HasColumnName("Дата");

        builder.HasOne(e => e.TeachingAssignment).WithMany(e => e.Assessments)
            .HasForeignKey(e => e.TeachingAssignmentId);

        builder.HasOne(e => e.ControlForm).WithMany(e => e.Assessments)
            .HasForeignKey(e => e.ControlFormId);
    }
}
