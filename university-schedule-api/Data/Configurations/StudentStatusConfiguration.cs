using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities;

namespace university_schedule_api.Data.Configurations;

public class StudentStatusConfiguration : IEntityTypeConfiguration<StudentStatus>
{
    public void Configure(EntityTypeBuilder<StudentStatus> builder)
    {
        builder.ToTable("СтатусыСтудентов");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(50);

        builder.HasIndex(e => e.Name).IsUnique();
    }
}
