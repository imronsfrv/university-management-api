using System.Net;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Attendances;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Reports;

[Collection(nameof(DatabaseCollection))]
public class AttendanceReportTests(TestDatabase database) : AttendanceApiTest(database)
{
    [Fact]
    public async Task The_period_picks_the_pairs()
    {
        var held = await HeldAsync();
        var first = await StudentAsync(held.Group.Id);
        var second = await StudentAsync(held.Group.Id);
        await MarkAsync(held.Teacher, held.Lesson.Id,
            Mark(first, AttendanceStatus.Late), Mark(second, AttendanceStatus.Absent));
        var url = $"reports/attendance/students?groupId={held.Group.Id}";

        var week = await GetAsync<AttendanceReportDto>(held.Office, $"{url}&period=Week&date=2026-09-20");
        var next = await GetAsync<AttendanceReportDto>(held.Office, $"{url}&period=Week&date=2026-09-21");
        var month = await GetAsync<AttendanceReportDto>(held.Office, $"{url}&period=Month&date=2026-09-30");
        var semester = await GetAsync<AttendanceReportDto>(held.Office, $"{url}&period=Semester&date=2026-10-01");
        var days = await GetAsync<AttendanceReportDto>(
            held.Office, $"{url}&dateFrom=2026-09-14&dateTo=2026-09-14");

        Assert.Equal((Day, Day.AddDays(6)), (week.DateFrom, week.DateTo));
        Assert.Equal(held.Group.Name, week.GroupName);
        Assert.Equal((2, 50d), (week.Totals.Total, week.Totals.Percent));
        Assert.Equal(100, week.Rows.Single(r => r.Id == first.Id).Percent);
        Assert.Empty(next.Rows);
        Assert.Equal((new DateOnly(2026, 9, 1), new DateOnly(2026, 9, 30)), (month.DateFrom, month.DateTo));
        Assert.Equal(new DateOnly(2026, 12, 30), semester.DateTo);
        Assert.All([month, semester, days], r => Assert.Equal(week.Rows.Count, r.Rows.Count));
        await ReportAssert.FilesAsync(held.Teacher, url + "&period=Week&date=2026-09-14");
    }

    [Fact]
    public async Task Groups_are_compared_within_a_faculty()
    {
        var held = await HeldAsync();
        var student = await StudentAsync(held.Group.Id);
        await MarkAsync(held.Teacher, held.Lesson.Id, Mark(student, AttendanceStatus.Present));
        var url = $"reports/attendance/groups?period=Month&date=2026-09-01&facultyId={await FacultyOfAsync(held.Group)}";
        var foreignDean = await SignInAsync(
            "DeanOffice", await FacultyOfAsync(await TestStructure.CreateGroupAsync(Database)));

        var report = await GetAsync<AttendanceReportDto>(held.Office, url);
        var foreign = await GetAsync<AttendanceReportDto>(foreignDean, url);

        Assert.Equal(held.Group.Id, Assert.Single(report.Rows).Id);
        Assert.Empty(foreign.Rows);
        await ReportAssert.FilesAsync(held.Office, url);
    }

    [Theory]
    [InlineData("students?period=Week")]
    [InlineData("groups")]
    [InlineData("groups?dateFrom=2026-09-01")]
    [InlineData("groups?dateFrom=2026-09-02&dateTo=2026-09-01")]
    [InlineData("groups?period=Semester&date=1950-01-01")]
    [InlineData("groups?semesterId=0")]
    public async Task What_is_missing_is_named(string query)
    {
        var office = await SignInAsync("AcademicOffice");

        var response = await office.GetAsync($"/api/v1/reports/attendance/{query}");

        await ResponseAssert.ProblemAsync(response, HttpStatusCode.BadRequest, "validation_failed");
    }
}
