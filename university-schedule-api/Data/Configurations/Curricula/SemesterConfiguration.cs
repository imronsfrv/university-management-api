using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Curricula;

namespace university_schedule_api.Data.Configurations.Curricula;

public class SemesterConfiguration : IEntityTypeConfiguration<Semester>
{
    public void Configure(EntityTypeBuilder<Semester> builder)
    {
        builder.ToTable("Семестры");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.AcademicYearId).HasColumnName("КодУчебногоГода");
        builder.Property(e => e.Number).HasColumnName("Номер");
        builder.Property(e => e.StartDate).HasColumnName("ДатаНачала");
        builder.Property(e => e.EndDate).HasColumnName("ДатаОкончания");

        builder.HasIndex(e => new { e.AcademicYearId, e.Number }).IsUnique();

        builder.HasOne(e => e.AcademicYear).WithMany(e => e.Semesters)
            .HasForeignKey(e => e.AcademicYearId);
    }
}
