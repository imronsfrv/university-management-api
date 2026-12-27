using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Options.Audit;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.CurrentUser;
using UniversityManagement.Api.Services.Dictionaries;

namespace UniversityManagement.Api.Services.TestData;

/// <summary>
/// The same services as those of the API, but with a clock of their own, called in the name of the
/// administrator. So the test data passes every check that the data of a user passes.
/// </summary>
public sealed class TestDataSession : IAsyncDisposable
{
    private readonly ServiceProvider _services;
    private UserAccess? _administrator;

    public TestDataSession(IConfiguration configuration, TimeProvider time)
    {
        var zone = configuration.GetSection(AuditOptions.Section).Get<AuditOptions>() ?? new AuditOptions();
        Clock = new TestDataClock(time.GetUtcNow(), TimeZoneInfo.FindSystemTimeZoneById(zone.TimeZone));

        var services = new ServiceCollection();
        services.AddSingleton(configuration);
        services.AddLogging();
        services.AddValidatorsFromAssemblyContaining<Program>();
        services.AddModules(configuration);
        services.AddSingleton<TimeProvider>(Clock);
        _services = services.BuildServiceProvider();
    }

    public TestDataClock Clock { get; }

    /// <returns>False when there is no active SuperAdmin.</returns>
    public async Task<bool> SignInAsync(CancellationToken cancellationToken)
    {
        await using var scope = _services.CreateAsyncScope();
        var userId = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Users
            .Where(u => u.IsActive && u.UserRoles.Any(r => r.Role.Name == RoleNames.SuperAdmin))
            .OrderBy(u => u.Id)
            .Select(u => (int?)u.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (userId is null)
        {
            return false;
        }

        _administrator = await scope.ServiceProvider.GetRequiredService<IUserAccessProvider>()
            .FindAsync(userId.Value, cancellationToken);
        return _administrator is not null;
    }

    /// <summary>One call of a service, in a scope of its own like a request.</summary>
    public async Task<TResult> RunAsync<TService, TResult>(Func<TService, Task<TResult>> action)
        where TService : notnull
    {
        await using var scope = _services.CreateAsyncScope();
        if (_administrator is not null)
        {
            scope.ServiceProvider.GetRequiredService<ICurrentUser>().ActAs(_administrator.UserId);
            var access = scope.ServiceProvider.GetRequiredService<ICurrentAccess>();
            access.SignIn(_administrator);
            access.Grant(new PermissionAccess(true, [], false));
        }

        return await action(scope.ServiceProvider.GetRequiredService<TService>());
    }

    /// <summary>Creates a record and returns its id.</summary>
    public async Task<int> CreateAsync<TDto, TQuery, TRequest>(TRequest request, CancellationToken cancellationToken)
        where TDto : IDto
        where TQuery : PageRequest =>
        (await RunAsync((ICrudService<TDto, TQuery, TRequest> service) =>
            service.CreateAsync(request, cancellationToken))).Id;

    /// <summary>Fills a dictionary with "name1", "name2" and so on.</summary>
    public async Task<IReadOnlyList<int>> CreateNamedAsync<TEntity>(
        string name, int count, CancellationToken cancellationToken)
        where TEntity : NamedEntity, new()
    {
        var ids = new List<int>();
        for (var number = 1; number <= count; number++)
        {
            var request = new NamedItemRequest($"{name}{number}");
            ids.Add((await RunAsync((DictionaryService<TEntity> service) =>
                service.CreateAsync(request, cancellationToken))).Id);
        }

        return ids;
    }

    public ValueTask DisposeAsync() => _services.DisposeAsync();
}
