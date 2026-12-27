using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Dictionaries;

namespace UniversityManagement.Api.Data.Configurations.Dictionaries;

public class LessonTypeConfiguration : NamedEntityConfiguration<LessonType>
{
    protected override string TableName => "ВидыЗанятий";

    protected override int NameLength => 50;

    protected override void ConfigureEntity(EntityTypeBuilder<LessonType> builder)
    {
        base.ConfigureEntity(builder);

        builder.Property(e => e.LoadType).HasColumnName("ВидНагрузки").HasMaxLength(20).HasConversion<string>();

        builder.HasIndex(e => e.LoadType).IsUnique().HasFilter(NotDeleted + " AND [ВидНагрузки] IS NOT NULL");
    }
}
