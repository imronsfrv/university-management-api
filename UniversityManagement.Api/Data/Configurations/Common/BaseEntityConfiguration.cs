using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Entities.Common;

namespace UniversityManagement.Api.Data.Configurations.Common;

/// <summary>The common columns, and hiding of deleted records from every query.</summary>
public abstract class BaseEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : BaseEntity
{
    /// <summary>Filter of unique indexes, the same as in db/003.</summary>
    protected const string NotDeleted = "[Удален] = 0";

    protected abstract string TableName { get; }

    public void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.ToTable(TableName);

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.CreatedAt).HasColumnName("Создан").HasPrecision(0).HasDefaultValueSql("(sysutcdatetime())");
        builder.Property(e => e.UpdatedAt).HasColumnName("Изменен").HasPrecision(0);
        builder.Property(e => e.IsDeleted).HasColumnName("Удален");

        builder.HasQueryFilter(e => !e.IsDeleted);

        ConfigureEntity(builder);
    }

    protected abstract void ConfigureEntity(EntityTypeBuilder<TEntity> builder);
}
