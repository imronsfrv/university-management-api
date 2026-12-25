using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Data.Configurations.Structure;

public class DepartmentConfiguration : BaseEntityConfiguration<Department>
{
    protected override string TableName => "Кафедры";

    protected override void ConfigureEntity(EntityTypeBuilder<Department> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(200);
        builder.Property(e => e.FacultyId).HasColumnName("КодФакультета");

        builder.HasIndex(e => e.Name).IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.Faculty).WithMany(e => e.Departments)
            .HasForeignKey(e => e.FacultyId);
    }
}
