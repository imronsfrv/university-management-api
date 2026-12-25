using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Data.Configurations.Structure;

public class GroupConfiguration : BaseEntityConfiguration<Group>
{
    protected override string TableName => "Группы";

    protected override void ConfigureEntity(EntityTypeBuilder<Group> builder)
    {
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(50);
        builder.Property(e => e.SpecialtyId).HasColumnName("КодСпециальности");
        builder.Property(e => e.Course).HasColumnName("Курс");
        builder.Property(e => e.AdmissionYear).HasColumnName("ГодПоступления");

        builder.HasIndex(e => e.Name).IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.Specialty).WithMany(e => e.Groups)
            .HasForeignKey(e => e.SpecialtyId);
    }
}
