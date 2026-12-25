using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Data.Configurations.Dictionaries;

public class ControlFormConfiguration : BaseEntityConfiguration<ControlForm>
{
    protected override string TableName => "ФормыКонтроля";

    protected override void ConfigureEntity(EntityTypeBuilder<ControlForm> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(50);
        builder.Property(e => e.IsPassFail).HasColumnName("ЗачетНезачет");

        builder.HasIndex(e => e.Name).IsUnique().HasFilter(NotDeleted);
    }
}
