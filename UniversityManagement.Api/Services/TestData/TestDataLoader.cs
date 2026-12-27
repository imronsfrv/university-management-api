using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Options.TestData;
using UniversityManagement.Api.Services.TestData.Model;
using UniversityManagement.Api.Services.TestData.Sections;
using UniversityManagement.Api.Validators.Access;

namespace UniversityManagement.Api.Services.TestData;

/// <summary>
/// Fills an empty database with test records, if TestData:Enabled says so. A database that already has
/// records of its own is left alone. The API answers once the loading is over.
/// </summary>
public class TestDataLoader(
    IConfiguration configuration, IOptions<TestDataOptions> options, TimeProvider time, ILogger<TestDataLoader> logger)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!options.Value.Enabled)
        {
            return;
        }

        try
        {
            await LoadAsync(cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // Every record is saved on its own, so what has been loaded stays.
            logger.LogError(exception, "The test data is not complete. Recreate the database to load it again");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    /// <returns>Whether the data has been loaded.</returns>
    public async Task<bool> LoadAsync(CancellationToken cancellationToken)
    {
        var password = options.Value.Password ?? "";
        var check = new CreateUserRequestValidator().Validate(
            new CreateUserRequest(AccountSection.Logins[0], password, AccountSection.Logins[0]));
        if (!check.IsValid)
        {
            logger.LogError("TestData:Password is not acceptable: {Errors}",
                string.Join(" ", check.Errors.Select(e => e.ErrorMessage)));
            return false;
        }

        await using var session = new TestDataSession(configuration, time);
        if (!await session.RunAsync((AppDbContext db) => IsEmptyAsync(db, cancellationToken)))
        {
            logger.LogInformation("The database already has records, so the test data is not loaded");
            return false;
        }

        if (!await session.SignInAsync(cancellationToken))
        {
            logger.LogError("There is no administrator to load the test data");
            return false;
        }

        logger.LogInformation("Loading the test data, this takes a while");
        var university = new TestUniversity(new TestDataCalendar(session.Clock.Today));
        session.Clock.MoveTo(TestDataCalendar.Start(university.Calendar.Year - 1, 1));
        ITestDataSection[] sections =
        [
            new StructureSection(session, university),
            new TeacherSection(session, university),
            new StudentSection(session, university),
            new CurriculumSection(session, university),
            new ScheduleSection(session, university),
            new AttendanceSection(session, university),
            new GradingSection(session, university),
            new InformationSection(session, university),
            new AccountSection(session, university, password)
        ];
        foreach (var section in sections)
        {
            await section.LoadAsync(cancellationToken);
        }

        logger.LogInformation("The test data is loaded. Accounts: {Logins}", string.Join(", ", AccountSection.Logins));
        return true;
    }

    /// <summary>The dictionaries that come with the schema do not count.</summary>
    private static async Task<bool> IsEmptyAsync(AppDbContext db, CancellationToken cancellationToken) =>
        !(await db.Faculties.AnyAsync(cancellationToken)
            || await db.Buildings.AnyAsync(cancellationToken)
            || await db.Subjects.AnyAsync(cancellationToken)
            || await db.Countries.AnyAsync(cancellationToken)
            || await db.Nationalities.AnyAsync(cancellationToken)
            || await db.AcademicYears.AnyAsync(cancellationToken)
            || await db.Bells.AnyAsync(cancellationToken)
            || await db.Teachers.AnyAsync(cancellationToken)
            || await db.Students.AnyAsync(cancellationToken)
            || await db.Users.AnyAsync(u => AccountSection.Logins.Contains(u.Login), cancellationToken));
}
