using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Teachers;

namespace university_schedule_api.Data.Configurations.Teachers;

public class TeacherConfiguration : BaseEntityConfiguration<Teacher>
{
    protected override string TableName => "Преподаватели";

    protected override void ConfigureEntity(EntityTypeBuilder<Teacher> builder)
    {
        builder.Property(e => e.LastName).HasColumnName("Фамилия").HasMaxLength(100);
        builder.Property(e => e.FirstName).HasColumnName("Имя").HasMaxLength(100);
        builder.Property(e => e.MiddleName).HasColumnName("Отчество").HasMaxLength(100);
        builder.Property(e => e.BirthDate).HasColumnName("ДатаРождения");
        builder.Property(e => e.Gender).HasColumnName("Пол").HasMaxLength(10);
        builder.Property(e => e.NationalityId).HasColumnName("КодНациональности");
        builder.Property(e => e.Address).HasColumnName("Адрес").HasMaxLength(300);
        builder.Property(e => e.Phone).HasColumnName("Телефон").HasMaxLength(30);
        builder.Property(e => e.Email).HasColumnName("ЭлектроннаяПочта").HasMaxLength(150);
        builder.Property(e => e.MaritalStatus).HasColumnName("СемейноеПоложение").HasMaxLength(50);
        builder.Property(e => e.ChildrenCount).HasColumnName("КоличествоДетей");
        builder.Property(e => e.AcademicDegree).HasColumnName("УченаяСтепень").HasMaxLength(100);
        builder.Property(e => e.AcademicTitle).HasColumnName("УченоеЗвание").HasMaxLength(100);
        builder.Property(e => e.Position).HasColumnName("Должность").HasMaxLength(150);
        builder.Property(e => e.DepartmentId).HasColumnName("КодКафедры");

        builder.HasOne(e => e.Department).WithMany(e => e.Teachers)
            .HasForeignKey(e => e.DepartmentId);

        builder.HasOne(e => e.Nationality).WithMany(e => e.Teachers)
            .HasForeignKey(e => e.NationalityId);
    }
}
