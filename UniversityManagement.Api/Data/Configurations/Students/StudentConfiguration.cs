using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Students;

namespace UniversityManagement.Api.Data.Configurations.Students;

public class StudentConfiguration : BaseEntityConfiguration<Student>
{
    protected override string TableName => "Студенты";

    protected override void ConfigureEntity(EntityTypeBuilder<Student> builder)
    {
        builder.Property(e => e.LastName).HasColumnName("Фамилия").HasMaxLength(100);
        builder.Property(e => e.FirstName).HasColumnName("Имя").HasMaxLength(100);
        builder.Property(e => e.MiddleName).HasColumnName("Отчество").HasMaxLength(100);
        builder.Property(e => e.BirthDate).HasColumnName("ДатаРождения");
        builder.Property(e => e.Gender).HasColumnName("Пол").HasMaxLength(10).HasConversion<string>();
        builder.Property(e => e.NationalityId).HasColumnName("КодНациональности");
        builder.Property(e => e.BirthCountryId).HasColumnName("КодСтраныРождения");
        builder.Property(e => e.CitizenshipCountryId).HasColumnName("КодСтраныГражданства");
        builder.Property(e => e.Region).HasColumnName("Область").HasMaxLength(100);
        builder.Property(e => e.City).HasColumnName("Город").HasMaxLength(100);
        builder.Property(e => e.District).HasColumnName("Район").HasMaxLength(100);
        builder.Property(e => e.VillageCouncil).HasColumnName("СельСовет").HasMaxLength(100);
        builder.Property(e => e.Village).HasColumnName("Село").HasMaxLength(100);
        builder.Property(e => e.Address).HasColumnName("Адрес").HasMaxLength(300);
        builder.Property(e => e.Phone).HasColumnName("Телефон").HasMaxLength(30);
        builder.Property(e => e.Email).HasColumnName("ЭлектроннаяПочта").HasMaxLength(150);
        builder.Property(e => e.Photo).HasColumnName("Фото");
        builder.Property(e => e.Education).HasColumnName("Образование").HasMaxLength(150);
        builder.Property(e => e.IsMilitaryLiable).HasColumnName("ВоенноОбязанный");
        builder.Property(e => e.MilitaryBranch).HasColumnName("ТипВойска").HasMaxLength(100);
        builder.Property(e => e.MilitaryUnit).HasColumnName("ВоинскаяЧасть").HasMaxLength(100);
        builder.Property(e => e.MilitaryRank).HasColumnName("ВоинскоеЗвание").HasMaxLength(100);
        builder.Property(e => e.IsOrphan).HasColumnName("Сирота");
        builder.Property(e => e.HasDisability).HasColumnName("Инвалид");
        builder.Property(e => e.MaritalStatus).HasColumnName("СемейноеПоложение").HasMaxLength(50);
        builder.Property(e => e.ChildrenCount).HasColumnName("КоличествоДетей");
        builder.Property(e => e.StatusId).HasColumnName("КодСтатуса");

        builder.HasOne(e => e.Nationality).WithMany(e => e.Students)
            .HasForeignKey(e => e.NationalityId);

        builder.HasOne(e => e.Status).WithMany(e => e.Students)
            .HasForeignKey(e => e.StatusId);

        builder.HasOne(e => e.BirthCountry).WithMany(e => e.Students)
            .HasForeignKey(e => e.BirthCountryId);

        builder.HasOne(e => e.CitizenshipCountry).WithMany(e => e.Citizens)
            .HasForeignKey(e => e.CitizenshipCountryId);
    }
}
