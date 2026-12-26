using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Curricula;

namespace university_schedule_api.Data.Configurations.Curricula;

public class CurriculumConfiguration : BaseEntityConfiguration<Curriculum>
{
    protected override string TableName => "УчебныеПланы";

    protected override void ConfigureEntity(EntityTypeBuilder<Curriculum> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(200);
        builder.Property(e => e.SpecialtyId).HasColumnName("КодСпециальности");
        builder.Property(e => e.AdmissionYear).HasColumnName("ГодПоступления");

        builder.Property(e => e.StudyForm).HasColumnName("ФормаОбучения").HasMaxLength(20).HasConversion<string>();

        builder.HasIndex(e => new { e.SpecialtyId, e.AdmissionYear, e.StudyForm }).IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.Specialty).WithMany(e => e.Curricula)
            .HasForeignKey(e => e.SpecialtyId);
    }
}
