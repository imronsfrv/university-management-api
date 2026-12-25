using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Students;

namespace university_schedule_api.Data.Configurations.Students;

public class StudentParentConfiguration : IEntityTypeConfiguration<StudentParent>
{
    public void Configure(EntityTypeBuilder<StudentParent> builder)
    {
        builder.ToTable("РодителиСтудентов");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.LastName).HasColumnName("Фамилия").HasMaxLength(100);
        builder.Property(e => e.FirstName).HasColumnName("Имя").HasMaxLength(100);
        builder.Property(e => e.MiddleName).HasColumnName("Отчество").HasMaxLength(100);
        builder.Property(e => e.StudentId).HasColumnName("КодСтудента");
        builder.Property(e => e.Relationship).HasColumnName("СтепеньРодства").HasMaxLength(20);
        builder.Property(e => e.Address).HasColumnName("Адрес").HasMaxLength(300);
        builder.Property(e => e.Phone).HasColumnName("Телефон").HasMaxLength(30);
        builder.Property(e => e.Email).HasColumnName("ЭлектроннаяПочта").HasMaxLength(50);

        builder.HasOne(e => e.Student).WithMany(e => e.StudentParents)
            .HasForeignKey(e => e.StudentId);
    }
}
