using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Data.Configurations.Structure;

public class GroupConfiguration : IEntityTypeConfiguration<Group>
{
    public void Configure(EntityTypeBuilder<Group> builder)
    {
        builder.ToTable("Группы");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(50);
        builder.Property(e => e.SpecialtyId).HasColumnName("КодСпециальности");
        builder.Property(e => e.Course).HasColumnName("Курс");
        builder.Property(e => e.AdmissionYear).HasColumnName("ГодПоступления");

        builder.HasIndex(e => e.Name).IsUnique();

        builder.HasOne(e => e.Specialty).WithMany(e => e.Groups)
            .HasForeignKey(e => e.SpecialtyId);
    }
}
