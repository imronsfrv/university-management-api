using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using university_schedule_api.Data.Configurations.Common;
using university_schedule_api.Entities.Access;

namespace university_schedule_api.Data.Configurations.Access;

public class UserConfiguration : BaseEntityConfiguration<User>
{
    protected override string TableName => "Пользователи";

    protected override void ConfigureEntity(EntityTypeBuilder<User> builder)
    {
        builder.Property(e => e.Login).HasColumnName("Логин").HasMaxLength(100);
        builder.Property(e => e.PasswordHash).HasColumnName("ХешПароля").HasMaxLength(256);
        builder.Property(e => e.DisplayName).HasColumnName("ОтображаемоеИмя").HasMaxLength(250);
        builder.Property(e => e.StudentId).HasColumnName("КодСтудента");
        builder.Property(e => e.TeacherId).HasColumnName("КодПреподавателя");
        builder.Property(e => e.IsActive).HasColumnName("Активен").HasDefaultValue(true);
        builder.Property(e => e.FailedLoginCount).HasColumnName("НеудачныхВходов");
        builder.Property(e => e.LockedUntil).HasColumnName("ЗаблокированДо").HasPrecision(0);

        builder.HasIndex(e => e.Login).IsUnique().HasFilter(NotDeleted);

        builder.HasOne(e => e.Teacher).WithOne(e => e.User)
            .HasForeignKey<User>(e => e.TeacherId);

        builder.HasOne(e => e.Student).WithOne(e => e.User)
            .HasForeignKey<User>(e => e.StudentId);
    }
}
