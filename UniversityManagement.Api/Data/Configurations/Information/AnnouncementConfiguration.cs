using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Information;

namespace UniversityManagement.Api.Data.Configurations.Information;

public class AnnouncementConfiguration : BaseEntityConfiguration<Announcement>
{
    protected override string TableName => "Объявления";

    protected override void ConfigureEntity(EntityTypeBuilder<Announcement> builder)
    {
        builder.Property(e => e.Title).HasColumnName("Заголовок").HasMaxLength(200);
        builder.Property(e => e.Text).HasColumnName("Текст");
    }
}
