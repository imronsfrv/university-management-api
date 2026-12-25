using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities;

namespace university_schedule_api.Data.Configurations;

public class SpecialtyConfiguration : IEntityTypeConfiguration<Specialty>
{
    public void Configure(EntityTypeBuilder<Specialty> builder)
    {
        builder.ToTable("Специальности");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(200);
        builder.Property(e => e.DepartmentId).HasColumnName("КодКафедры");

        builder.HasIndex(e => e.Name).IsUnique();

        builder.HasOne(e => e.Department).WithMany(e => e.Specialties)
            .HasForeignKey(e => e.DepartmentId);
    }
}
