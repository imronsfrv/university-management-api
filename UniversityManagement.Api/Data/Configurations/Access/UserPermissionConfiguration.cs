using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Access;

namespace UniversityManagement.Api.Data.Configurations.Access;

public class UserPermissionConfiguration : BaseEntityConfiguration<UserPermission>
{
    protected override string TableName => "ПользователиРазрешения";

    protected override void ConfigureEntity(EntityTypeBuilder<UserPermission> builder)
    {
        builder.Property(e => e.UserId).HasColumnName("КодПользователя");
        builder.Property(e => e.PermissionId).HasColumnName("КодРазрешения");
        builder.Property(e => e.Scope).HasColumnName("Область").HasMaxLength(10).HasConversion<string>();
        builder.Property(e => e.FacultyId).HasColumnName("КодФакультета");

        builder.HasIndex(e => new { e.UserId, e.PermissionId, e.Scope, e.FacultyId })
            .IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.User).WithMany(e => e.UserPermissions)
            .HasForeignKey(e => e.UserId);

        builder.HasOne(e => e.Permission).WithMany(e => e.UserPermissions)
            .HasForeignKey(e => e.PermissionId);

        builder.HasOne(e => e.Faculty).WithMany(e => e.UserPermissions)
            .HasForeignKey(e => e.FacultyId);
    }
}
