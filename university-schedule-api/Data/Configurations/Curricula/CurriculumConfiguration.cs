using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Curricula;

namespace university_schedule_api.Data.Configurations.Curricula;

public class CurriculumConfiguration : IEntityTypeConfiguration<Curriculum>
{
    public void Configure(EntityTypeBuilder<Curriculum> builder)
    {
        builder.ToTable("УчебныеПланы");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(200);
        builder.Property(e => e.SpecialtyId).HasColumnName("КодСпециальности");
        builder.Property(e => e.AdmissionYear).HasColumnName("ГодПоступления");

        builder.HasIndex(e => new { e.SpecialtyId, e.AdmissionYear }).IsUnique();

        builder.HasOne(e => e.Specialty).WithMany(e => e.Curricula)
            .HasForeignKey(e => e.SpecialtyId);
    }
}
