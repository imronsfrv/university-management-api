using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Access;

namespace university_schedule_api.Data.Configurations.Access;

public class RoleConfiguration : BaseEntityConfiguration<Role>
{
    protected override string TableName => "Роли";

    protected override void ConfigureEntity(EntityTypeBuilder<Role> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Имя").HasMaxLength(50);
        builder.Property(e => e.Title).HasColumnName("Название").HasMaxLength(100);
        builder.Property(e => e.RequiresFaculty).HasColumnName("ТребуетФакультет");

        builder.HasIndex(e => e.Name).IsUnique().HasFilter(NotDeleted);
    }
}
