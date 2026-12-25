using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Access;

namespace university_schedule_api.Data.Configurations.Access;

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("Разрешения");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.Name).HasColumnName("Имя").HasMaxLength(100);
        builder.Property(e => e.Description).HasColumnName("Описание").HasMaxLength(250);

        builder.HasIndex(e => e.Name).IsUnique();
    }
}
