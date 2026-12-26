using university_schedule_api.Authorization;
using university_schedule_api.DTOs.Access;

namespace university_schedule_api.Services.Access.Permissions;

/// <summary>The sections of the interface and what each of them needs; later stages add theirs.</summary>
public static class Menu
{
    private static readonly (string Permission, MenuItemDto Item)[] Items =
    [
        (PermissionNames.UsersRead, new MenuItemDto("users", "Пользователи")),
        (PermissionNames.AuditRead, new MenuItemDto("audit", "Журнал изменений"))
    ];

    public static IReadOnlyList<MenuItemDto> For(UserAccess user) =>
        Items.Where(i => user.Find(i.Permission) is not null).Select(i => i.Item).ToList();
}
