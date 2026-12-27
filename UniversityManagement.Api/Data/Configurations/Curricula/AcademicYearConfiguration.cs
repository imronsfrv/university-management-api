using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Curricula;

namespace UniversityManagement.Api.Data.Configurations.Curricula;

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
