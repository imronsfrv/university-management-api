using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Students;

namespace UniversityManagement.Api.Data.Configurations.Students;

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
