using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityManagement.Api.Data.Configurations.Common;
using UniversityManagement.Api.Entities.Curricula;

namespace UniversityManagement.Api.Data.Configurations.Curricula;

public class CurriculumItemConfiguration : BaseEntityConfiguration<CurriculumItem>
{
    protected override string TableName => "ПредметыПланов";

    protected override void ConfigureEntity(EntityTypeBuilder<CurriculumItem> builder)
    {
        builder.Property(e => e.CurriculumId).HasColumnName("КодУчебногоПлана");
        builder.Property(e => e.SubjectId).HasColumnName("КодПредмета");
        builder.Property(e => e.Semester).HasColumnName("Семестр");
        builder.Property(e => e.ControlFormId).HasColumnName("КодФормыКонтроля");
        builder.Property(e => e.LectureHours).HasColumnName("Лекции");
        builder.Property(e => e.PracticeHours).HasColumnName("Практическое");
        builder.Property(e => e.SeminarHours).HasColumnName("Семинары");
        builder.Property(e => e.LabHours).HasColumnName("Лабораторные");
        builder.Property(e => e.CreditHours).HasColumnName("Зачет");
        builder.Property(e => e.ConsultationHours).HasColumnName("Консультация");
        builder.Property(e => e.ExamHours).HasColumnName("Экзамен");
        builder.Property(e => e.RatingHours).HasColumnName("Рейтинг");
        builder.Property(e => e.OtherHours).HasColumnName("ДругиеРаботы");
        builder.Property(e => e.SelfStudyHours).HasColumnName("СамостоятельнаяРабота");
        builder.Property(e => e.HasCoursework).HasColumnName("Курсовые");

        builder.HasIndex(e => new { e.CurriculumId, e.SubjectId, e.Semester }).IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.Subject).WithMany(e => e.CurriculumItems)
            .HasForeignKey(e => e.SubjectId);

        builder.HasOne(e => e.Curriculum).WithMany(e => e.CurriculumItems)
            .HasForeignKey(e => e.CurriculumId);

        builder.HasOne(e => e.ControlForm).WithMany(e => e.CurriculumItems)
            .HasForeignKey(e => e.ControlFormId);
    }
}
