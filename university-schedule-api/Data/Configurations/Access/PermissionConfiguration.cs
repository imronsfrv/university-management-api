using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Access;

namespace university_schedule_api.Data.Configurations.Access;

public class PermissionConfiguration : BaseEntityConfiguration<Permission>
{
    protected override string TableName => "Разрешения";

    protected override void ConfigureEntity(EntityTypeBuilder<Permission> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Имя").HasMaxLength(100);
        builder.Property(e => e.Description).HasColumnName("Описание").HasMaxLength(250);

        builder.HasIndex(e => e.Name).IsUnique().HasFilter(NotDeleted);
    }
}
