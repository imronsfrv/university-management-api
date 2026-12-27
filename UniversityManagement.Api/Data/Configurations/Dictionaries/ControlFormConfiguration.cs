using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Dictionaries;

namespace UniversityManagement.Api.Data.Configurations.Dictionaries;

public class ControlFormConfiguration : NamedEntityConfiguration<ControlForm>
{
    protected override string TableName => "ФормыКонтроля";

    protected override int NameLength => 50;

    protected override void ConfigureEntity(EntityTypeBuilder<ControlForm> builder)
    {
        base.ConfigureEntity(builder);

        builder.Property(e => e.IsPassFail).HasColumnName("ЗачетНезачет");
    }
}
