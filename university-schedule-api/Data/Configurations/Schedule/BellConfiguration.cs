using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Schedule;

namespace university_schedule_api.Data.Configurations.Schedule;

public class BellConfiguration : BaseEntityConfiguration<Bell>
{
    protected override string TableName => "РасписаниеЗвонков";

    protected override void ConfigureEntity(EntityTypeBuilder<Bell> builder)
    {
        builder.Property(e => e.PairNumber).HasColumnName("Пара");
        builder.Property(e => e.StartTime).HasColumnName("ВремяНачала").HasPrecision(0);
        builder.Property(e => e.EndTime).HasColumnName("ВремяОкончания").HasPrecision(0);

        builder.HasIndex(e => e.PairNumber).IsUnique().HasFilter(NotDeleted);
    }
}
