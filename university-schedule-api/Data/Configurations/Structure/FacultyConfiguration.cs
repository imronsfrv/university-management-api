using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Data.Configurations.Structure;

public class FacultyConfiguration : BaseEntityConfiguration<Faculty>
{
    protected override string TableName => "Факультеты";

    protected override void ConfigureEntity(EntityTypeBuilder<Faculty> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(200);

        builder.HasIndex(e => e.Name).IsUnique().HasFilter(NotDeleted);
    }
}
