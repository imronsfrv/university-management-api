using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Entities.Teachers;

namespace UniversityManagement.Api.Entities.Access;

public class User : BaseEntity
{
    public string Login { get; set; } = null!;
    [AuditMasked]
    public string PasswordHash { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public int? StudentId { get; set; }
    public int? TeacherId { get; set; }
    public bool IsActive { get; set; } = true;
    public int FailedLoginCount { get; set; }
    public DateTime? LockedUntil { get; set; }

    public Teacher? Teacher { get; set; }
    public Student? Student { get; set; }
    public ICollection<UserRole> UserRoles { get; } = [];
    public ICollection<UserPermission> UserPermissions { get; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; } = [];
}
