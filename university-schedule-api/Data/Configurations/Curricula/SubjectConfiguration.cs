using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Curricula;

namespace university_schedule_api.Data.Configurations.Curricula;

public class SubjectConfiguration : BaseEntityConfiguration<Subject>
{
    protected override string TableName => "Предметы";

    protected override void ConfigureEntity(EntityTypeBuilder<Subject> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(200);

        builder.HasIndex(e => e.Name).IsUnique().HasFilter(NotDeleted);
    }
}
