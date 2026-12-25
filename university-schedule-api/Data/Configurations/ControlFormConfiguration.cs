using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities;

namespace university_schedule_api.Data.Configurations;

public class ControlFormConfiguration : IEntityTypeConfiguration<ControlForm>
{
    public void Configure(EntityTypeBuilder<ControlForm> builder)
    {
        builder.ToTable("ФормыКонтроля");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(50);
        builder.Property(e => e.IsPassFail).HasColumnName("ЗачетНезачет");

        builder.HasIndex(e => e.Name).IsUnique();
    }
}
