using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.TestData;

[Collection(nameof(DatabaseCollection))]
public class TestDataLoaderTests(TestDatabase database, LoadedTestData data)
    : ApiTest(database), IClassFixture<LoadedTestData>
{
    [Fact]
    public async Task Everything_is_loaded_once()
    {
        Assert.True(data.IsLoaded);
        Assert.False(await LoadedTestData.Loader(Database, TestUsers.Password).LoadAsync(default));

        await using var context = Database.CreateContext();
        Assert.Equal(2, await context.Faculties.CountAsync());
        Assert.Equal(7, await context.Groups.CountAsync());
        Assert.Equal(12, await context.Teachers.CountAsync());
        Assert.Equal(75, await context.Students.CountAsync());
        Assert.Equal(5, await context.Curricula.CountAsync());
        foreach (var status in Enum.GetValues<StudentStatusKey>())
        {
            Assert.True(await context.Students.AnyAsync(s => s.Status.Key == status), status.ToString());
        }

        foreach (var type in Enum.GetValues<StudentMovementType>())
        {
            Assert.True(await context.StudentMovements.AnyAsync(m => m.Type == type), type.ToString());
        }
    }

    [Theory]
    [InlineData("admin1", "Admin")]
    [InlineData("dean1", "DeanOffice")]
    [InlineData("dean2", "DeanOffice")]
    [InlineData("office1", "AcademicOffice")]
    [InlineData("teacher1", "Teacher")]
    [InlineData("teacher2", "Teacher")]
    [InlineData("teacher3", "DeanOffice", "Teacher")]
    [InlineData("student1", "Student")]
    [InlineData("student2", "Student")]
    public async Task Every_role_has_an_account(string login, params string[] roles)
    {
        var client = await Api.LoginAsync(login);

        var me = await GetAsync<CurrentUserResponse>(client, "auth/me");

        Assert.Equal(roles, me.Roles.Select(r => r.Name).Order());
    }

    [Fact]
    public async Task The_schedule_covers_the_past_and_the_future()
    {
        await using var context = Database.CreateContext();
        var entries = await context.ScheduleEntries.AsNoTracking()
            .Include(e => e.Lesson!.Attendances)
            .Include(e => e.TeachingAssignment)
            .ToListAsync();

        Assert.InRange(entries.Select(e => e.Week).Distinct().Count(), 6, 7);
        Assert.Contains(entries, e => e.Date > LoadedTestData.Today);
        Assert.All(entries.Where(e => e.Lesson is not null), e => Assert.True(e.Date < LoadedTestData.Today));
        Assert.Contains(entries, e => e.Date < LoadedTestData.Today && e.Lesson is null);
        Assert.Contains(entries, e => e.Lesson is { Attendances.Count: 0 });
        Assert.Contains(entries, e => e.Lesson is { Attendances.Count: > 0 });
        Assert.Contains(entries, e => e.Subgroup == 2);
        Assert.Equal(2, entries.Count(e => e.TeacherId != e.TeachingAssignment.TeacherId));
        Assert.Contains(entries.GroupBy(e => (e.Date, e.PairNumber, e.ClassroomId)), lecture => lecture.Count() == 3);
    }

    [Fact]
    public async Task Marks_are_dated_the_day_they_were_given()
    {
        await using var context = Database.CreateContext();
        var statements = await context.Assessments.AsNoTracking()
            .Include(a => a.Grades)
            .Where(a => a.Kind == AssessmentKind.Final || a.Kind == AssessmentKind.Coursework)
            .ToListAsync();

        Assert.All(statements.SelectMany(a => a.Grades.Select(g => (g.GradedOn, a.Date))),
            grade => Assert.Equal(grade.Date, grade.GradedOn));
        Assert.Contains(statements, a => a.Attempt == 3);
        Assert.Contains(statements, a => a.Grades.Any(g => g.IsAbsent));
        Assert.Equal(LoadedTestData.Today, Assert.Single(statements, a => a.ClosedAt is null).Date);
        Assert.False(await context.Grades.AnyAsync(g => g.GradedOn > LoadedTestData.Today));
    }

    [Fact]
    public async Task Each_role_sees_its_own_part()
    {
        var admin = await ListAsync<StudentDto>(await Api.LoginAsync("admin1"), "students?pageSize=100");
        var first = await ListAsync<StudentDto>(await Api.LoginAsync("dean1"), "students?pageSize=100");
        var second = await ListAsync<StudentDto>(await Api.LoginAsync("dean2"), "students?pageSize=100");
        var teacher = await ListAsync<ScheduleEntryDto>(await Api.LoginAsync("teacher1"), "scheduleEntries");
        var good = await ListAsync<AcademicDebtDto>(await Api.LoginAsync("student1"), "academicDebts");
        var weak = await ListAsync<AcademicDebtDto>(await Api.LoginAsync("student2"), "academicDebts");

        Assert.Equal(75, admin.Count);
        Assert.NotEmpty(first);
        Assert.NotEmpty(second);
        Assert.Equal(admin.Count, first.Count + second.Count);
        Assert.Contains(teacher, e => e.TeacherName == "Преподаватель1 Имя1 Отчество1");
        Assert.Empty(good);
        Assert.NotEmpty(weak);
        Assert.All(weak, d => Assert.Equal("Студент2 Имя2 Отчество2", d.StudentName));
    }
}
