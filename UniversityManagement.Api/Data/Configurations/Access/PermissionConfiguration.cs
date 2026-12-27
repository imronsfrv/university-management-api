using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Access;

namespace UniversityManagement.Api.Data.Configurations.Access;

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
