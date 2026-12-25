namespace university_schedule_api.Entities.Access;

public class Permission
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;

    public ICollection<RolePermission> RolePermissions { get; } = [];
}
