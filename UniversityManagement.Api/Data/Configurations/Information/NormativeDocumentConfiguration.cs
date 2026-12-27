using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Information;

namespace UniversityManagement.Api.Data.Configurations.Information;

public class NormativeDocumentConfiguration : BaseEntityConfiguration<NormativeDocument>
{
    protected override string TableName => "НормативныеДокументы";

    protected override void ConfigureEntity(EntityTypeBuilder<NormativeDocument> builder)
    {
        builder.Property(e => e.Title).HasColumnName("Название").HasMaxLength(200);
        builder.Property(e => e.Description).HasColumnName("Описание").HasMaxLength(1000);
        builder.Property(e => e.FileName).HasColumnName("ИмяФайла").HasMaxLength(255);
        builder.Property(e => e.ContentType).HasColumnName("ТипФайла").HasMaxLength(100);
        builder.Property(e => e.Size).HasColumnName("Размер");
        builder.Property(e => e.Content).HasColumnName("Содержимое");
    }
}
