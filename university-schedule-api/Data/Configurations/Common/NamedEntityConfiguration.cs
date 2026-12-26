using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Common;

namespace university_schedule_api.Data.Configurations.Common;

public abstract class NamedEntityConfiguration<TEntity> : BaseEntityConfiguration<TEntity>
    where TEntity : NamedEntity
{
    protected abstract int NameLength { get; }

    protected override void ConfigureEntity(EntityTypeBuilder<TEntity> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(NameLength);

        builder.HasIndex(e => e.Name).IsUnique().HasFilter(NotDeleted);
    }
}
