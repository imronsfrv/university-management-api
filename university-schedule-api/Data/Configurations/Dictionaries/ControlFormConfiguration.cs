using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Data.Configurations.Dictionaries;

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
