using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Data.Configurations.Structure;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Кафедры");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(200);
        builder.Property(e => e.FacultyId).HasColumnName("КодФакультета");

        builder.HasIndex(e => e.Name).IsUnique();

        builder.HasOne(e => e.Faculty).WithMany(e => e.Departments)
            .HasForeignKey(e => e.FacultyId);
    }
}
