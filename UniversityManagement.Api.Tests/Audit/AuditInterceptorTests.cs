using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Moq;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Entities.Audit;
using UniversityManagement.Api.Entities.Dictionaries;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.CurrentUser;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Audit;

[Collection(nameof(DatabaseCollection))]
public class AuditInterceptorTests(TestDatabase database)
{
    [Fact]
    public async Task Insert_update_and_delete_are_recorded_with_old_and_new_values()
    {
        await using var context = CreateContext(ip: "10.0.0.1");
        var country = new Country { Name = Unique() };
        var original = country.Name;

        context.Add(country);
        await context.SaveChangesAsync();
        var added = await LastEntryAsync(context, nameof(Country), country.Id);

        country.Name = Unique();
        await context.SaveChangesAsync();
        var modified = await LastEntryAsync(context, nameof(Country), country.Id);

        context.Remove(country);
        await context.SaveChangesAsync();
        var deleted = await LastEntryAsync(context, nameof(Country), country.Id);

        Assert.Equal(AuditOperation.Added, added.Operation);
        Assert.Equal(("name", null, original), Assert.Single(Changes(added)));
        Assert.Equal("10.0.0.1", added.AuditLog.IpAddress);
        Assert.Null(added.AuditLog.UserId);

        Assert.Equal(AuditOperation.Modified, modified.Operation);
        Assert.Equal(("name", original, country.Name), Assert.Single(Changes(modified)));

        Assert.Equal(AuditOperation.Deleted, deleted.Operation);
        Assert.Equal(("name", country.Name, null), Assert.Single(Changes(deleted)));
    }

    [Fact]
    public async Task One_save_makes_one_log_with_all_its_objects()
    {
        await using var context = CreateContext();
        var user = NewUser();
        var roleId = await context.Roles.Where(r => r.Name == "Teacher").Select(r => r.Id).SingleAsync();
        user.UserRoles.Add(new UserRole { RoleId = roleId });

        context.Add(user);
        await context.SaveChangesAsync();

        var userEntry = await LastEntryAsync(context, nameof(User), user.Id);
        var roleEntry = await LastEntryAsync(context, nameof(UserRole), user.UserRoles.Single().Id);
        Assert.Equal(userEntry.AuditLogId, roleEntry.AuditLogId);
        Assert.Equal(user.Id, userEntry.TargetUserId);
        Assert.Equal(user.Id, roleEntry.TargetUserId);
        Assert.Contains(("userId", null, user.Id.ToString()), Changes(roleEntry));
    }

    [Fact]
    public async Task Author_is_recorded_and_password_hash_is_never_written()
    {
        await using var setup = CreateContext();
        var author = NewUser();
        setup.Add(author);
        await setup.SaveChangesAsync();

        await using var context = CreateContext(userId: author.Id);
        var user = NewUser();
        context.Add(user);
        await context.SaveChangesAsync();
        user.PasswordHash = "another-secret-hash";
        await context.SaveChangesAsync();

        var entry = await LastEntryAsync(context, nameof(User), user.Id);
        Assert.Equal(author.Id, entry.AuditLog.UserId);
        Assert.Equal(("passwordHash", "******", "******"), Assert.Single(Changes(entry)));
        Assert.False(await context.AuditLogEntries.AnyAsync(e => e.Changes.Contains("secret-hash")));
    }

    [Fact]
    public async Task Deactivating_a_user_is_a_change_and_deleting_is_a_deletion()
    {
        await using var context = CreateContext();
        var user = NewUser();
        context.Add(user);
        await context.SaveChangesAsync();

        user.IsActive = false;
        await context.SaveChangesAsync();

        var deactivated = await LastEntryAsync(context, nameof(User), user.Id);
        context.Remove(user);
        await context.SaveChangesAsync();
        var deleted = await LastEntryAsync(context, nameof(User), user.Id);

        Assert.Equal(AuditOperation.Modified, deactivated.Operation);
        Assert.Equal(("isActive", "True", "False"), Assert.Single(Changes(deactivated)));
        Assert.Equal(AuditOperation.Deleted, deleted.Operation);
        Assert.All(Changes(deleted), change => Assert.Null(change.New));
        Assert.Contains(("passwordHash", "******", null), Changes(deleted));
    }

    [Fact]
    public async Task Composite_key_is_written_into_the_changes()
    {
        await using var context = CreateContext();
        var role = new Role { Name = Unique(), Title = "Тест" };
        var permissionId = await context.Permissions.Select(p => p.Id).FirstAsync();
        var link = new RolePermission { Role = role, PermissionId = permissionId, Scope = PermissionScope.All };
        context.Add(link);
        await context.SaveChangesAsync();

        link.Scope = PermissionScope.Own;
        await context.SaveChangesAsync();

        var entry = await context.AuditLogEntries
            .Where(e => e.EntityName == nameof(RolePermission))
            .OrderByDescending(e => e.Id)
            .FirstAsync();
        Assert.Null(entry.EntityId);
        Assert.Equal(
            [
                ("permissionId", permissionId.ToString(), permissionId.ToString()),
                ("roleId", role.Id.ToString(), role.Id.ToString()),
                ("scope", "All", "Own")
            ],
            Changes(entry).OrderBy(c => c.Name, StringComparer.Ordinal));
    }

    [Fact]
    public async Task Nothing_is_logged_when_nothing_changed_or_the_save_failed()
    {
        await using var context = CreateContext();
        var country = new Country { Name = Unique() };
        context.Add(country);
        await context.SaveChangesAsync();
        var before = await context.AuditLogs.CountAsync();

        context.Update(country);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        context.Add(new Country { Name = country.Name });
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
        context.ChangeTracker.Clear();

        Assert.Equal(before, await context.AuditLogs.CountAsync());
        Assert.Null(context.Database.CurrentTransaction);
    }

    private AppDbContext CreateContext(int? userId = null, string? ip = null)
    {
        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(u => u.UserId).Returns(userId);
        currentUser.SetupGet(u => u.IpAddress).Returns(ip);
        return database.CreateContext(currentUser.Object);
    }

    private static string Unique() => Guid.NewGuid().ToString("N")[..20];

    private static User NewUser() => new() { Login = Unique(), PasswordHash = "secret-hash", DisplayName = "Тест" };

    private static Task<AuditLogEntry> LastEntryAsync(AppDbContext context, string entityName, int entityId) =>
        context.AuditLogEntries
            .AsNoTracking()
            .Include(e => e.AuditLog)
            .Where(e => e.EntityName == entityName && e.EntityId == entityId)
            .OrderByDescending(e => e.Id)
            .FirstAsync();

    private static List<(string Name, string? Old, string? New)> Changes(AuditLogEntry entry) =>
        JsonDocument.Parse(entry.Changes).RootElement.EnumerateArray()
            .Select(c => (
                c.GetProperty("name").GetString()!,
                Text(c.GetProperty("oldValue")),
                Text(c.GetProperty("newValue"))))
            .ToList();

    private static string? Text(JsonElement value) =>
        value.ValueKind == JsonValueKind.Null ? null : value.ToString();
}
