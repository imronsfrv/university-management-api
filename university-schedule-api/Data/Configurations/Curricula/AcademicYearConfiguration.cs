using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Curricula;

namespace university_schedule_api.Data.Configurations.Curricula;

public class AcademicYearConfiguration : NamedEntityConfiguration<AcademicYear>
{
    protected override string TableName => "УчебныеГоды";

    protected override int NameLength => 20;

    protected override void ConfigureEntity(EntityTypeBuilder<AcademicYear> builder)
    {
        base.ConfigureEntity(builder);

        builder.Property(e => e.StartDate).HasColumnName("ДатаНачала");
        builder.Property(e => e.EndDate).HasColumnName("ДатаОкончания");
    }
}
