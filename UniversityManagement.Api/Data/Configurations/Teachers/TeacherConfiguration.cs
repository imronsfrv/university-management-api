using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Teachers;

namespace UniversityManagement.Api.Data.Configurations.Teachers;

public class TeacherConfiguration : BaseEntityConfiguration<Teacher>
{
    protected override string TableName => "Преподаватели";

    protected override void ConfigureEntity(EntityTypeBuilder<Teacher> builder)
    {
        builder.Property(e => e.LastName).HasColumnName("Фамилия").HasMaxLength(100);
        builder.Property(e => e.FirstName).HasColumnName("Имя").HasMaxLength(100);
        builder.Property(e => e.MiddleName).HasColumnName("Отчество").HasMaxLength(100);
        builder.Property(e => e.BirthDate).HasColumnName("ДатаРождения");
        builder.Property(e => e.Gender).HasColumnName("Пол").HasMaxLength(10).HasConversion<string>();
        builder.Property(e => e.NationalityId).HasColumnName("КодНациональности");
        builder.Property(e => e.Address).HasColumnName("Адрес").HasMaxLength(300);
        builder.Property(e => e.Phone).HasColumnName("Телефон").HasMaxLength(30);
        builder.Property(e => e.Email).HasColumnName("ЭлектроннаяПочта").HasMaxLength(150);
        builder.Property(e => e.MaritalStatus).HasColumnName("СемейноеПоложение").HasMaxLength(50);
        builder.Property(e => e.ChildrenCount).HasColumnName("КоличествоДетей");
        builder.Property(e => e.AcademicDegree).HasColumnName("УченаяСтепень").HasMaxLength(100);
        builder.Property(e => e.AcademicTitle).HasColumnName("УченоеЗвание").HasMaxLength(100);
        builder.Property(e => e.PositionId).HasColumnName("КодДолжности");
        builder.Property(e => e.Rate).HasColumnName("Ставка").HasPrecision(3, 2);
        builder.Property(e => e.Specialization).HasColumnName("Специализация").HasMaxLength(250);
        builder.Property(e => e.DepartmentId).HasColumnName("КодКафедры");

        builder.HasOne(e => e.Department).WithMany(e => e.Teachers)
            .HasForeignKey(e => e.DepartmentId);

        builder.HasOne(e => e.Nationality).WithMany(e => e.Teachers)
            .HasForeignKey(e => e.NationalityId);

        builder.HasOne(e => e.Position).WithMany(e => e.Teachers)
            .HasForeignKey(e => e.PositionId);
    }
}
