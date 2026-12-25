using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Students;

namespace university_schedule_api.Data.Configurations.Students;

public class StudentStatusConfiguration : BaseEntityConfiguration<StudentStatus>
{
    protected override string TableName => "СтатусыСтудентов";

    protected override void ConfigureEntity(EntityTypeBuilder<StudentStatus> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(50);

        builder.HasIndex(e => e.Name).IsUnique().HasFilter(NotDeleted);
    }
}
