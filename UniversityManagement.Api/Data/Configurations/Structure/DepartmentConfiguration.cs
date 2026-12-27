using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Structure;

namespace UniversityManagement.Api.Data.Configurations.Structure;

public class DepartmentConfiguration : NamedEntityConfiguration<Department>
{
    protected override string TableName => "Кафедры";

    protected override int NameLength => 200;

    protected override void ConfigureEntity(EntityTypeBuilder<Department> builder)
    {
        base.ConfigureEntity(builder);

        builder.Property(e => e.FacultyId).HasColumnName("КодФакультета");

        builder.HasOne(e => e.Faculty).WithMany(e => e.Departments)
            .HasForeignKey(e => e.FacultyId);
    }
}
