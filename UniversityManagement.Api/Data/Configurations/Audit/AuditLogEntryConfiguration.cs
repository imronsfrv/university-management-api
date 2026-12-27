using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Entities.Audit;

namespace UniversityManagement.Api.Data.Configurations.Audit;

public class AuditLogEntryConfiguration : IEntityTypeConfiguration<AuditLogEntry>
{
    public void Configure(EntityTypeBuilder<AuditLogEntry> builder)
    {
        builder.ToTable("ЗаписиЖурнала");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.AuditLogId).HasColumnName("КодЖурнала");
        builder.Property(e => e.Operation).HasColumnName("Операция");
        builder.Property(e => e.EntityName).HasColumnName("Сущность").HasMaxLength(128);
        builder.Property(e => e.EntityId).HasColumnName("КодСущности");
        builder.Property(e => e.TargetUserId).HasColumnName("КодЦелевогоПользователя");
        builder.Property(e => e.Changes).HasColumnName("Изменения");

        builder.HasOne(e => e.AuditLog).WithMany(e => e.Entries)
            .HasForeignKey(e => e.AuditLogId);

        builder.HasOne(e => e.TargetUser).WithMany()
            .HasForeignKey(e => e.TargetUserId);
    }
}
