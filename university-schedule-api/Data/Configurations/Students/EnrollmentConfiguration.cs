using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Students;

namespace university_schedule_api.Data.Configurations.Students;

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("СтудентыГрупп");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.StudentId).HasColumnName("КодСтудента");
        builder.Property(e => e.GroupId).HasColumnName("КодГруппы");
        builder.Property(e => e.EnrolledOn).HasColumnName("ДатаЗачисления");
        builder.Property(e => e.ExpelledOn).HasColumnName("ДатаОтчисления");

        builder.HasIndex(e => e.StudentId).IsUnique().HasFilter("([ДатаОтчисления] IS NULL)");

        builder.HasOne(e => e.Group).WithMany(e => e.Enrollments)
            .HasForeignKey(e => e.GroupId);

        builder.HasOne(e => e.Student).WithMany(e => e.Enrollments)
            .HasForeignKey(e => e.StudentId);
    }
}
