using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Students;

namespace UniversityManagement.Api.Data.Configurations.Students;

public class StudentParentConfiguration : BaseEntityConfiguration<StudentParent>
{
    protected override string TableName => "РодителиСтудентов";

    protected override void ConfigureEntity(EntityTypeBuilder<StudentParent> builder)
    {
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
