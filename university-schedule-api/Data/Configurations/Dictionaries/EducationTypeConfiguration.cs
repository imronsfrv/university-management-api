using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Data.Configurations.Dictionaries;

public class EducationTypeConfiguration : IEntityTypeConfiguration<EducationType>
{
    public void Configure(EntityTypeBuilder<EducationType> builder)
    {
        builder.ToTable("ВидыОбразования");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(50);

        builder.HasIndex(e => e.Name).IsUnique();
    }
}
