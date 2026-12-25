using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Data.Configurations.Dictionaries;

public class LessonTypeConfiguration : BaseEntityConfiguration<LessonType>
{
    protected override string TableName => "ВидыЗанятий";

    protected override void ConfigureEntity(EntityTypeBuilder<LessonType> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(50);

        builder.HasIndex(e => e.Name).IsUnique().HasFilter(NotDeleted);
    }
}
