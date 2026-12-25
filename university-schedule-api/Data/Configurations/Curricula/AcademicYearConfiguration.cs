using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Curricula;

namespace university_schedule_api.Data.Configurations.Curricula;

public class AcademicYearConfiguration : BaseEntityConfiguration<AcademicYear>
{
    protected override string TableName => "УчебныеГоды";

    protected override void ConfigureEntity(EntityTypeBuilder<AcademicYear> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(20);
        builder.Property(e => e.StartDate).HasColumnName("ДатаНачала");
        builder.Property(e => e.EndDate).HasColumnName("ДатаОкончания");

        builder.HasIndex(e => e.Name).IsUnique().HasFilter(NotDeleted);
    }
}
