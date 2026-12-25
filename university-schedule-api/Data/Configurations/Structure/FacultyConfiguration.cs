using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Data.Configurations.Structure;

public class FacultyConfiguration : IEntityTypeConfiguration<Faculty>
{
    public void Configure(EntityTypeBuilder<Faculty> builder)
    {
        builder.ToTable("Факультеты");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(200);

        builder.HasIndex(e => e.Name).IsUnique();
    }
}
