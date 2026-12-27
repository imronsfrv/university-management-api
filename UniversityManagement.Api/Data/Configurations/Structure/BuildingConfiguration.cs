using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Structure;

namespace UniversityManagement.Api.Data.Configurations.Structure;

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
