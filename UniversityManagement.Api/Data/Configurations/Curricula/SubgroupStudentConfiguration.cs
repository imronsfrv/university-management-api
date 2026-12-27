using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Curricula;

namespace UniversityManagement.Api.Data.Configurations.Curricula;

public class SubgroupStudentConfiguration : BaseEntityConfiguration<SubgroupStudent>
{
    protected override string TableName => "СтудентыПодгрупп";

    protected override void ConfigureEntity(EntityTypeBuilder<SubgroupStudent> builder)
    {
        builder.Property(e => e.StudentId).HasColumnName("КодСтудента");
        builder.Property(e => e.TeachingAssignmentId).HasColumnName("КодДисциплины");

        builder.HasIndex(e => new { e.TeachingAssignmentId, e.StudentId }).IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.Student).WithMany(e => e.Subgroups)
            .HasForeignKey(e => e.StudentId);

        builder.HasOne(e => e.TeachingAssignment).WithMany(e => e.SubgroupStudents)
            .HasForeignKey(e => e.TeachingAssignmentId);
    }
}
