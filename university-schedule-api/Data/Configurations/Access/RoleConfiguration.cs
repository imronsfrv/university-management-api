using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Access;

namespace university_schedule_api.Data.Configurations.Access;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Роли");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.Name).HasColumnName("Имя").HasMaxLength(50);
        builder.Property(e => e.Title).HasColumnName("Название").HasMaxLength(100);
        builder.Property(e => e.RequiresFaculty).HasColumnName("ТребуетФакультет");

        builder.HasIndex(e => e.Name).IsUnique();
    }
}
