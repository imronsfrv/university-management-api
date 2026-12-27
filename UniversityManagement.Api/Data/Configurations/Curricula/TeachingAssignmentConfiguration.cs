using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Curricula;

namespace UniversityManagement.Api.Data.Configurations.Curricula;

public class TeachingAssignmentConfiguration : BaseEntityConfiguration<TeachingAssignment>
{
    protected override string TableName => "Дисциплина";

    protected override void ConfigureEntity(EntityTypeBuilder<TeachingAssignment> builder)
    {
        builder.Property(e => e.CurriculumItemId).HasColumnName("КодПредметаПлана");
        builder.Property(e => e.TeacherId).HasColumnName("КодПреподавателя");
        builder.Property(e => e.GroupId).HasColumnName("КодГруппы");
        builder.Property(e => e.SemesterId).HasColumnName("КодСеместра");
        builder.Property(e => e.LoadType).HasColumnName("ВидНагрузки").HasMaxLength(20).HasConversion<string>();
        builder.Property(e => e.Subgroup).HasColumnName("Подгруппа");
        builder.Property(e => e.Stream).HasColumnName("Поток");

        builder.HasIndex(e => new { e.CurriculumItemId, e.GroupId, e.LoadType, e.Subgroup })
            .IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.CurriculumItem).WithMany(e => e.TeachingAssignments)
            .HasForeignKey(e => e.CurriculumItemId);

        builder.HasOne(e => e.Group).WithMany(e => e.TeachingAssignments)
            .HasForeignKey(e => e.GroupId);

        builder.HasOne(e => e.Teacher).WithMany(e => e.TeachingAssignments)
            .HasForeignKey(e => e.TeacherId);

        builder.HasOne(e => e.Semester).WithMany(e => e.TeachingAssignments)
            .HasForeignKey(e => e.SemesterId);
    }
}
