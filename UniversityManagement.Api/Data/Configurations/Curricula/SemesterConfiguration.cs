using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Curricula;

namespace UniversityManagement.Api.Data.Configurations.Curricula;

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
