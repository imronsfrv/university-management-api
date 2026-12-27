using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Students;

namespace UniversityManagement.Api.Data.Configurations.Students;

public class EnrollmentConfiguration : BaseEntityConfiguration<Enrollment>
{
    protected override string TableName => "СтудентыГрупп";

    protected override void ConfigureEntity(EntityTypeBuilder<Enrollment> builder)
    {
        builder.Property(e => e.StudentId).HasColumnName("КодСтудента");
        builder.Property(e => e.GroupId).HasColumnName("КодГруппы");
        builder.Property(e => e.EnrolledOn).HasColumnName("ДатаЗачисления");
        builder.Property(e => e.ExpelledOn).HasColumnName("ДатаОтчисления");

        builder.HasIndex(e => e.StudentId).IsUnique().HasFilter($"([ДатаОтчисления] IS NULL AND {NotDeleted})");

        builder.HasOne(e => e.Group).WithMany(e => e.Enrollments)
            .HasForeignKey(e => e.GroupId);

        builder.HasOne(e => e.Student).WithMany(e => e.Enrollments)
            .HasForeignKey(e => e.StudentId);
    }
}
