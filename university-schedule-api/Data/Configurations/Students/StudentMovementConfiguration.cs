using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Students;

namespace university_schedule_api.Data.Configurations.Students;

public class StudentMovementConfiguration : BaseEntityConfiguration<StudentMovement>
{
    protected override string TableName => "ДвижениеСтудентов";

    protected override void ConfigureEntity(EntityTypeBuilder<StudentMovement> builder)
    {
        builder.Property(e => e.StudentId).HasColumnName("КодСтудента");
        builder.Property(e => e.Type).HasColumnName("Вид").HasMaxLength(20).HasConversion<string>();
        builder.Property(e => e.OrderNumber).HasColumnName("НомерПриказа").HasMaxLength(50);
        builder.Property(e => e.Date).HasColumnName("Дата");
        builder.Property(e => e.Reason).HasColumnName("Причина").HasMaxLength(500);
        builder.Property(e => e.GroupId).HasColumnName("КодГруппы");
        builder.Property(e => e.PreviousGroupId).HasColumnName("КодПредыдущейГруппы");

        builder.HasOne(e => e.Student).WithMany(e => e.Movements)
            .HasForeignKey(e => e.StudentId);

        builder.HasOne(e => e.Group).WithMany(e => e.StudentMovements)
            .HasForeignKey(e => e.GroupId);

        builder.HasOne(e => e.PreviousGroup).WithMany(e => e.StudentMovementsFrom)
            .HasForeignKey(e => e.PreviousGroupId);
    }
}
