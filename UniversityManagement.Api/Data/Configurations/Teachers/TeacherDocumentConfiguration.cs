using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Teachers;

namespace UniversityManagement.Api.Data.Configurations.Teachers;

public class TeacherDocumentConfiguration : BaseEntityConfiguration<TeacherDocument>
{
    protected override string TableName => "ДокументыПреподавателей";

    protected override void ConfigureEntity(EntityTypeBuilder<TeacherDocument> builder)
    {
        builder.Property(e => e.TeacherId).HasColumnName("КодПреподавателя");
        builder.Property(e => e.DocumentType).HasColumnName("ВидДокумента").HasMaxLength(100);
        builder.Property(e => e.Series).HasColumnName("Серия").HasMaxLength(50);
        builder.Property(e => e.Number).HasColumnName("Номер").HasMaxLength(50);
        builder.Property(e => e.IssuedOn).HasColumnName("ДатаВыдачи");
        builder.Property(e => e.IssuedBy).HasColumnName("МестоВыдачи").HasMaxLength(250);
        builder.Property(e => e.EducationTypeId).HasColumnName("КодВидаОбразования");
        builder.Property(e => e.Institution).HasColumnName("УчебноеЗаведение").HasMaxLength(250);

        builder.Property(e => e.FileName).HasColumnName("ИмяФайла").HasMaxLength(255);
        builder.Property(e => e.ContentType).HasColumnName("ТипФайла").HasMaxLength(100);
        builder.Property(e => e.Size).HasColumnName("Размер");
        builder.Property(e => e.Content).HasColumnName("Содержимое");

        builder.HasOne(e => e.EducationType).WithMany(e => e.TeacherDocuments)
            .HasForeignKey(e => e.EducationTypeId);

        builder.HasOne(e => e.Teacher).WithMany(e => e.TeacherDocuments)
            .HasForeignKey(e => e.TeacherId);
    }
}
