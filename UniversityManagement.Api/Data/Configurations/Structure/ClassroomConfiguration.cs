using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Structure;

namespace UniversityManagement.Api.Data.Configurations.Structure;

public class ClassroomConfiguration : BaseEntityConfiguration<Classroom>
{
    protected override string TableName => "Аудитории";

    protected override void ConfigureEntity(EntityTypeBuilder<Classroom> builder)
    {
        builder.Property(e => e.Number).HasColumnName("Номер");
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(50);
        builder.Property(e => e.ClassroomTypeId).HasColumnName("КодТипаАудитории");

        builder.Property(e => e.BuildingId).HasColumnName("КодКорпуса");
        builder.Property(e => e.Floor).HasColumnName("Этаж");
        builder.Property(e => e.Capacity).HasColumnName("Вместимость");
        builder.Property(e => e.Equipment).HasColumnName("Оснащение").HasMaxLength(500);

        builder.HasIndex(e => new { e.BuildingId, e.Number }).IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.Building).WithMany(e => e.Classrooms)
            .HasForeignKey(e => e.BuildingId);

        builder.HasOne(e => e.ClassroomType).WithMany(e => e.Classrooms)
            .HasForeignKey(e => e.ClassroomTypeId);
    }
}
