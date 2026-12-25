using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Curricula;

namespace university_schedule_api.Data.Configurations.Curricula;

public class SemesterConfiguration : BaseEntityConfiguration<Semester>
{
    protected override string TableName => "Семестры";

    protected override void ConfigureEntity(EntityTypeBuilder<Semester> builder)
    {
        builder.Property(e => e.AcademicYearId).HasColumnName("КодУчебногоГода");
        builder.Property(e => e.Number).HasColumnName("Номер");
        builder.Property(e => e.StartDate).HasColumnName("ДатаНачала");
        builder.Property(e => e.EndDate).HasColumnName("ДатаОкончания");

        builder.HasIndex(e => new { e.AcademicYearId, e.Number }).IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.AcademicYear).WithMany(e => e.Semesters)
            .HasForeignKey(e => e.AcademicYearId);
    }
}
