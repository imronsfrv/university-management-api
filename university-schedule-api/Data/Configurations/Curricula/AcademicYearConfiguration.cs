using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Curricula;

namespace university_schedule_api.Data.Configurations.Curricula;

public class AcademicYearConfiguration : IEntityTypeConfiguration<AcademicYear>
{
    public void Configure(EntityTypeBuilder<AcademicYear> builder)
    {
        builder.ToTable("УчебныеГоды");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(20);
        builder.Property(e => e.StartDate).HasColumnName("ДатаНачала");
        builder.Property(e => e.EndDate).HasColumnName("ДатаОкончания");

        builder.HasIndex(e => e.Name).IsUnique();
    }
}
