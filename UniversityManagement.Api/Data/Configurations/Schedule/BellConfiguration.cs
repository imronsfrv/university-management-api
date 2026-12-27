using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Schedule;

namespace UniversityManagement.Api.Data.Configurations.Schedule;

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
