using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Grading;

namespace UniversityManagement.Api.Data.Configurations.Grading;

public class AssessmentConfiguration : BaseEntityConfiguration<Assessment>
{
    protected override string TableName => "КонтрольныеМероприятия";

    protected override void ConfigureEntity(EntityTypeBuilder<Assessment> builder)
    {
        builder.Property(e => e.TeachingAssignmentId).HasColumnName("КодДисциплины");
        builder.Property(e => e.ControlFormId).HasColumnName("КодФормыКонтроля");
        builder.Property(e => e.Kind).HasColumnName("Вид").HasMaxLength(20).HasConversion<string>();
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(200);
        builder.Property(e => e.Date).HasColumnName("Дата");
        builder.Property(e => e.Attempt).HasColumnName("Попытка").HasDefaultValue((byte)1);
        builder.Property(e => e.ClosedAt).HasColumnName("Закрыта");

        builder.HasOne(e => e.TeachingAssignment).WithMany(e => e.Assessments)
            .HasForeignKey(e => e.TeachingAssignmentId);

        builder.HasOne(e => e.ControlForm).WithMany(e => e.Assessments)
            .HasForeignKey(e => e.ControlFormId);
    }
}
