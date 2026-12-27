using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Structure;

namespace UniversityManagement.Api.Data.Configurations.Structure;

public class GroupConfiguration : NamedEntityConfiguration<Group>
{
    protected override string TableName => "Группы";

    protected override int NameLength => 50;

    protected override void ConfigureEntity(EntityTypeBuilder<Group> builder)
    {
        base.ConfigureEntity(builder);

        builder.Property(e => e.SpecialtyId).HasColumnName("КодСпециальности");
        builder.Property(e => e.EducationTypeId).HasColumnName("КодВидаОбразования");
        builder.Property(e => e.StudyForm).HasColumnName("ФормаОбучения").HasMaxLength(20).HasConversion<string>();
        builder.Property(e => e.Course).HasColumnName("Курс");
        builder.Property(e => e.AdmissionYear).HasColumnName("ГодПоступления");

        builder.HasOne(e => e.Specialty).WithMany(e => e.Groups)
            .HasForeignKey(e => e.SpecialtyId);

        builder.HasOne(e => e.EducationType).WithMany(e => e.Groups)
            .HasForeignKey(e => e.EducationTypeId);
    }
}
