using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Data.Lifecycle;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Lifecycle;

/// <summary>Two requests of the same moment: one has passed its checks but has not saved yet.</summary>
[Collection(nameof(DatabaseCollection))]
public class ReferenceLockTests(TestDatabase database)
{
    [Fact]
    public async Task A_record_that_is_getting_its_first_use_cannot_be_removed()
    {
        var faculty = await FacultyAsync();
        var pause = new PauseBeforeSaving();
        await using var user = CreateContext(pause);
        await using var remover = database.CreateContext();

        user.Add(new Department { Name = Unique(), FacultyId = faculty.Id });
        var use = user.SaveChangesAsync();
        await pause.Reached;
        remover.Remove(await remover.Faculties.SingleAsync(f => f.Id == faculty.Id));
        var removal = remover.SaveChangesAsync();
        await LetItRunAsync(removal);
        pause.Continue();

        await use;
        Assert.Equal(ErrorKeys.RecordInUse, (await Assert.ThrowsAsync<AppException>(() => removal)).Key);
    }

    [Fact]
    public async Task A_record_that_is_being_removed_cannot_be_used()
    {
        var faculty = await FacultyAsync();
        var pause = new PauseBeforeSaving();
        await using var remover = CreateContext(pause);
        await using var user = database.CreateContext();

        remover.Remove(await remover.Faculties.SingleAsync(f => f.Id == faculty.Id));
        var removal = remover.SaveChangesAsync();
        await pause.Reached;
        user.Add(new Department { Name = Unique(), FacultyId = faculty.Id });
        var use = user.SaveChangesAsync();
        await LetItRunAsync(use);
        pause.Continue();

        await removal;
        Assert.Equal(ErrorKeys.RelatedNotFound, (await Assert.ThrowsAsync<AppException>(() => use)).Key);
    }

    [Fact]
    public async Task Those_who_use_the_same_record_do_not_wait_for_each_other()
    {
        var faculty = await FacultyAsync();
        var pause = new PauseBeforeSaving();
        await using var first = CreateContext(pause);
        await using var second = database.CreateContext();

        first.Add(new Department { Name = Unique(), FacultyId = faculty.Id });
        var paused = first.SaveChangesAsync();
        await pause.Reached;
        second.Add(new Department { Name = Unique(), FacultyId = faculty.Id });
        await second.SaveChangesAsync().WaitAsync(TimeSpan.FromSeconds(5));
        pause.Continue();

        await paused;
    }

    /// <summary>Long enough to finish if nothing holds it.</summary>
    private static Task LetItRunAsync(Task task) => Task.WhenAny(task, Task.Delay(500));

    private async Task<Faculty> FacultyAsync()
    {
        await using var context = database.CreateContext();
        var faculty = new Faculty { Name = Unique() };
        context.Add(faculty);
        await context.SaveChangesAsync();
        return faculty;
    }

    private AppDbContext CreateContext(PauseBeforeSaving pause) => new(
        new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(database.ConnectionString)
            .AddInterceptors(new EntityLifecycleInterceptor(TimeProvider.System), pause)
            .Options);

    private static string Unique() => Guid.NewGuid().ToString("N")[..20];

    /// <summary>Goes after the interceptor with the checks.</summary>
    private sealed class PauseBeforeSaving : SaveChangesInterceptor
    {
        private readonly TaskCompletionSource _reached = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly TaskCompletionSource _continue = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task Reached => _reached.Task;

        public void Continue() => _continue.SetResult();

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            _reached.SetResult();
            await _continue.Task;
            return result;
        }
    }
}
