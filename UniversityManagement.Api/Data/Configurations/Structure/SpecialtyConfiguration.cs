using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Structure;

namespace UniversityManagement.Api.Data.Configurations.Structure;

public class SpecialtyConfiguration : BaseEntityConfiguration<Specialty>
{
    protected override string TableName => "Специальности";

    protected override void ConfigureEntity(EntityTypeBuilder<Specialty> builder)
    {
        builder.Property(e => e.Code).HasColumnName("Шифр").HasMaxLength(20);
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(200);
        builder.Property(e => e.DepartmentId).HasColumnName("КодКафедры");

        builder.HasIndex(e => e.Code).IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.Department).WithMany(e => e.Specialties)
            .HasForeignKey(e => e.DepartmentId);
    }
}
