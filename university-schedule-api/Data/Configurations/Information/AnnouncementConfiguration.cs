using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Information;

namespace university_schedule_api.Data.Configurations.Information;

public class AnnouncementConfiguration : BaseEntityConfiguration<Announcement>
{
    protected override string TableName => "Объявления";

    protected override void ConfigureEntity(EntityTypeBuilder<Announcement> builder)
    {
        builder.Property(e => e.Title).HasColumnName("Заголовок").HasMaxLength(200);
        builder.Property(e => e.Text).HasColumnName("Текст");
    }
}
