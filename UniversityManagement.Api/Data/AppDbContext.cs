using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data.Converters;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Entities.Audit;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Entities.Dictionaries;
using UniversityManagement.Api.Entities.Grading;
using UniversityManagement.Api.Entities.Information;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Entities.Teachers;

namespace UniversityManagement.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<Assessment> Assessments => Set<Assessment>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<AuditLogEntry> AuditLogEntries => Set<AuditLogEntry>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Bell> Bells => Set<Bell>();
    public DbSet<Building> Buildings => Set<Building>();
    public DbSet<ClassroomType> ClassroomTypes => Set<ClassroomType>();
    public DbSet<Classroom> Classrooms => Set<Classroom>();
    public DbSet<ControlForm> ControlForms => Set<ControlForm>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Curriculum> Curricula => Set<Curriculum>();
    public DbSet<CurriculumItem> CurriculumItems => Set<CurriculumItem>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<EducationType> EducationTypes => Set<EducationType>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Faculty> Faculties => Set<Faculty>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<LessonType> LessonTypes => Set<LessonType>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Nationality> Nationalities => Set<Nationality>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<NormativeDocument> NormativeDocuments => Set<NormativeDocument>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<ScheduleEntry> ScheduleEntries => Set<ScheduleEntry>();
    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<StudentDocument> StudentDocuments => Set<StudentDocument>();
    public DbSet<StudentMovement> StudentMovements => Set<StudentMovement>();
    public DbSet<StudentParent> StudentParents => Set<StudentParent>();
    public DbSet<StudentStatus> StudentStatuses => Set<StudentStatus>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<TeacherDocument> TeacherDocuments => Set<TeacherDocument>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<TeachingAssignment> TeachingAssignments => Set<TeachingAssignment>();
    public DbSet<SubgroupStudent> SubgroupStudents => Set<SubgroupStudent>();
    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<User> Users => Set<User>();

    /// <summary>
    /// Always in a transaction: the checks before the save, the save itself and the audit log belong together.
    /// </summary>
    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        if (Database.CurrentTransaction is not null)
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        // Disposing an uncommitted transaction rolls it back.
        await using var transaction = await Database.BeginTransactionAsync(cancellationToken);
        var saved = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return saved;
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Removing a record only marks it, so EF must leave the records that point to it alone.
        foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.ClientNoAction;
        }
    }
}
