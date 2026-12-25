using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Data.Configurations.Structure;

public class ClassroomConfiguration : IEntityTypeConfiguration<Classroom>
{
    public void Configure(EntityTypeBuilder<Classroom> builder)
    {
        builder.ToTable("Аудитории");

        builder.Property(e => e.Id).HasColumnName("Код");
        builder.Property(e => e.Number).HasColumnName("Номер");
        builder.Property(e => e.Name).HasColumnName("Название").HasMaxLength(50);
        builder.Property(e => e.ClassroomTypeId).HasColumnName("КодТипаАудитории");

        builder.HasOne(e => e.ClassroomType).WithMany(e => e.Classrooms)
            .HasForeignKey(e => e.ClassroomTypeId);
    }
}
