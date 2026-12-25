using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Data.Configurations.Dictionaries;

public class CountryConfiguration : BaseEntityConfiguration<Country>
{
    protected override string TableName => "Страны";

    protected override void ConfigureEntity(EntityTypeBuilder<Country> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(100);

        builder.HasIndex(e => e.Name).IsUnique().HasFilter(NotDeleted);
    }
}
