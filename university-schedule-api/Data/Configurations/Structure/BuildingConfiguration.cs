using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Data.Configurations.Structure;

public class BuildingConfiguration : NamedEntityConfiguration<Building>
{
    protected override string TableName => "Корпуса";

    protected override int NameLength => 100;

    protected override void ConfigureEntity(EntityTypeBuilder<Building> builder)
    {
        base.ConfigureEntity(builder);

        builder.Property(e => e.Address).HasColumnName("Адрес").HasMaxLength(300);
    }
}
