using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Access;

namespace UniversityManagement.Api.Data.Configurations.Access;

public class UserRoleConfiguration : BaseEntityConfiguration<UserRole>
{
    protected override string TableName => "ПользователиРоли";

    protected override void ConfigureEntity(EntityTypeBuilder<UserRole> builder)
    {
        builder.Property(e => e.UserId).HasColumnName("КодПользователя");
        builder.Property(e => e.RoleId).HasColumnName("КодРоли");
        builder.Property(e => e.FacultyId).HasColumnName("КодФакультета");

        builder.HasIndex(e => new { e.UserId, e.RoleId, e.FacultyId }).IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.User).WithMany(e => e.UserRoles)
            .HasForeignKey(e => e.UserId);

        builder.HasOne(e => e.Role).WithMany(e => e.UserRoles)
            .HasForeignKey(e => e.RoleId);

        builder.HasOne(e => e.Faculty).WithMany(e => e.UserRoles)
            .HasForeignKey(e => e.FacultyId);
    }
}
