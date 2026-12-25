using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Data.Configurations.Dictionaries;

public class EducationTypeConfiguration : BaseEntityConfiguration<EducationType>
{
    protected override string TableName => "ВидыОбразования";

    protected override void ConfigureEntity(EntityTypeBuilder<EducationType> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(50);

        builder.HasIndex(e => e.Name).IsUnique().HasFilter(NotDeleted);
    }
}
