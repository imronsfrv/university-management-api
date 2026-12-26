using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Students;

namespace university_schedule_api.Data.Configurations.Students;

public class StudentStatusConfiguration : NamedEntityConfiguration<StudentStatus>
{
    protected override string TableName => "СтатусыСтудентов";

    protected override int NameLength => 50;

    protected override void ConfigureEntity(EntityTypeBuilder<StudentStatus> builder)
    {
        base.ConfigureEntity(builder);

        builder.Property(e => e.Key).HasColumnName("Ключ").HasMaxLength(20).HasConversion<string>();
        builder.HasIndex(e => e.Key).IsUnique().HasFilter(NotDeleted);
    }
}
