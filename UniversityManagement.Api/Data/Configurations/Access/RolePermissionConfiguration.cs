using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Entities.Access;

namespace UniversityManagement.Api.Data.Configurations.Access;

public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.ToTable("РолиРазрешения");
        builder.HasQueryFilter(e => !e.Role.IsDeleted && !e.Permission.IsDeleted);
        builder.HasKey(e => new { e.RoleId, e.PermissionId });

        builder.Property(e => e.RoleId).HasColumnName("КодРоли");
        builder.Property(e => e.PermissionId).HasColumnName("КодРазрешения");
        builder.Property(e => e.Scope).HasColumnName("Область").HasMaxLength(10).HasConversion<string>();

        builder.HasOne(e => e.Permission).WithMany(e => e.RolePermissions)
            .HasForeignKey(e => e.PermissionId);

        builder.HasOne(e => e.Role).WithMany(e => e.RolePermissions)
            .HasForeignKey(e => e.RoleId);
    }
}
