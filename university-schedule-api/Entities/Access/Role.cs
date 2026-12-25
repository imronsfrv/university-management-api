namespace university_schedule_api.Entities.Access;

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Title { get; set; } = null!;
    public bool RequiresFaculty { get; set; }

    public ICollection<UserRole> UserRoles { get; } = [];
    public ICollection<RolePermission> RolePermissions { get; } = [];
}
