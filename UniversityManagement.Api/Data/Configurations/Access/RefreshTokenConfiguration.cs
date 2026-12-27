using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Entities.Access;

namespace UniversityManagement.Api.Data.Configurations.Access;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("ТокеныОбновления");
        builder.HasQueryFilter(e => !e.User.IsDeleted);

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.UserId).HasColumnName("КодПользователя");
        builder.Property(e => e.TokenHash).HasColumnName("ХешТокена").HasMaxLength(32).IsFixedLength();
        builder.Property(e => e.CreatedAt).HasColumnName("Создан").HasPrecision(0).HasDefaultValueSql("(sysutcdatetime())");
        builder.Property(e => e.ExpiresAt).HasColumnName("Истекает").HasPrecision(0);
        builder.Property(e => e.RevokedAt).HasColumnName("Отозван").HasPrecision(0);
        builder.Property(e => e.ReplacedById).HasColumnName("КодЗамены");

        builder.HasIndex(e => e.TokenHash).IsUnique();

        builder.HasOne(e => e.ReplacedBy).WithMany(e => e.Replaces)
            .HasForeignKey(e => e.ReplacedById);

        builder.HasOne(e => e.User).WithMany(e => e.RefreshTokens)
            .HasForeignKey(e => e.UserId);
    }
}
