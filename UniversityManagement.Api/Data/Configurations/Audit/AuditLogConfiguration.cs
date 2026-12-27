using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Entities.Audit;

namespace UniversityManagement.Api.Data.Configurations.Audit;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("ЖурналИзменений");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.CreatedAt).HasColumnName("Дата").HasPrecision(3).HasDefaultValueSql("(sysutcdatetime())");
        builder.Property(e => e.UserId).HasColumnName("КодПользователя");
        builder.Property(e => e.IpAddress).HasColumnName("IPАдрес").HasMaxLength(45);

        builder.HasOne(e => e.User).WithMany()
            .HasForeignKey(e => e.UserId);
    }
}
