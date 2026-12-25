using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Data.Configurations.Structure;

public class ClassroomTypeConfiguration : BaseEntityConfiguration<ClassroomType>
{
    protected override string TableName => "ТипыАудиторий";

    protected override void ConfigureEntity(EntityTypeBuilder<ClassroomType> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(100);

        builder.HasIndex(e => e.Name).IsUnique().HasFilter(NotDeleted);
    }
}
