using System.Net;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;
using UniversityManagement.Api.Tests.Schedule;

namespace UniversityManagement.Api.Tests.Reports;

[Collection(nameof(DatabaseCollection))]
public class UniversityReportTests(TestDatabase database) : ClassApiTest(database)
{
    [Fact]
    public async Task The_load_compares_the_plan_with_the_held_pairs()
    {
        var (office, group, item) = await SubjectAsync();
        var second = await SiblingAsync(group);
        var lecture = await LectureAsync(office, group, item, stream: 1);
        await LectureAsync(office, second, item, stream: 1, teacherId: lecture.TeacherId);
        var classroom = await ClassroomAsync();
        var teacher = await TeacherAsync(lecture.TeacherId);
        var entry = await ScheduleAsync(office, lecture.Id, classroom);
        await PostAsync<LessonDto>(teacher, "lessons", new LessonRequest(entry.Id));
        // Given by a colleague instead, so it counts for the colleague.
        var substitute = await TeacherIdAsync(group);
        var replaced = await PostAsync<ScheduleEntryDto>(office, "scheduleEntries",
            new ScheduleEntryRequest(lecture.Id, Day, 2, classroom, substitute));
        await PostAsync<LessonDto>(await TeacherAsync(substitute), "lessons", new LessonRequest(replaced.Id));
        var url = $"reports/teachingLoad?academicYearId={await YearIdAsync()}";

        var own = await GetAsync<TeachingLoadReportDto>(teacher, url);
        var other = await GetAsync<TeachingLoadReportDto>(office, $"{url}&semesterNumber=1&teacherId={substitute}");
        var spring = await GetAsync<TeachingLoadReportDto>(teacher, url + "&semesterNumber=2");

        var row = Assert.Single(own.Teachers);
        Assert.Equal((lecture.TeacherId, 30, 2, 6.7), (row.TeacherId, row.Planned.Total, row.Held.Lecture, row.HeldPercent));
        Assert.Equal((2, (double?)null), (other.Held.Total, Assert.Single(other.Teachers).HeldPercent));
        Assert.Equal((0, 0), (spring.Planned.Total, spring.Held.Total));
        await ReportAssert.FilesAsync(teacher, url);
    }

    [Fact]
    public async Task The_contingent_counts_those_in_groups_today()
    {
        var group = await GroupAsync();
        var second = await SiblingAsync(group);
        var facultyId = await FacultyOfAsync(group);
        await StudentAsync(group.Id);
        var onLeave = await StudentAsync(second.Id);
        var expelled = await StudentAsync(second.Id);
        await OrderAsync(onLeave.Id, StudentMovementType.AcademicLeave, Day);
        await OrderAsync(expelled.Id, StudentMovementType.Expelled, Day);
        var dean = await SignInAsync("DeanOffice", facultyId);

        var report = await GetAsync<ContingentDto>(dean, "reports/contingent");

        var faculty = Assert.Single(report.Faculties);
        Assert.Equal(facultyId, faculty.FacultyId);
        Assert.Equal(new ContingentFiguresDto(2, 2, 1, 1, 2, 0, 2, 0, 0), report.Totals);
        Assert.Equal(report.Totals, Assert.Single(faculty.Courses).Figures);
        await ReportAssert.FilesAsync(dean, "reports/contingent");
    }

    [Fact]
    public async Task A_classroom_is_full_with_five_pairs_six_days_a_week()
    {
        var (office, group, item) = await SubjectAsync();
        var second = await SiblingAsync(group);
        var lecture = await LectureAsync(office, group, item, stream: 1);
        await LectureAsync(office, second, item, stream: 1, teacherId: lecture.TeacherId);
        var classroom = await ClassroomAsync();
        await ScheduleAsync(office, lecture.Id, classroom);
        await ScheduleAsync(office, lecture.Id, classroom, Day.AddDays(1), pair: 2);
        await using var context = Database.CreateContext();
        var buildingId = await context.Classrooms.Where(c => c.Id == classroom).Select(c => c.BuildingId).SingleAsync();
        var url = $"reports/classroomLoad?period=Week&date={Day:yyyy-MM-dd}&buildingId={buildingId}";

        var report = await GetAsync<ClassroomLoadDto>(office, url);

        Assert.Equal(30, report.AvailablePairs);
        var row = Assert.Single(report.Classrooms);
        Assert.Equal((classroom, 2, 6.7), (row.ClassroomId, row.UsedPairs, row.Percent));
        Assert.Equal((2, 6.7), (report.UsedPairs, report.Percent));
        await ReportAssert.FilesAsync(office, url);
    }

    [Fact]
    public async Task Figures_of_the_university_are_not_for_teachers_and_students()
    {
        var teacher = await TeacherAsync(await TeacherIdAsync(await GroupAsync()));
        var student = await SignInAsync("Student");
        var office = await SignInAsync("AcademicOffice");

        var seen = (await GetAsync<List<ReportInfoDto>>(teacher, "reports")).Select(r => r.Key).ToList();
        var all = await GetAsync<List<ReportInfoDto>>(office, "reports");

        foreach (var report in new[] { "contingent", "classroomLoad?period=Week" })
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await teacher.GetAsync($"/api/v1/reports/{report}")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await student.GetAsync($"/api/v1/reports/{report}")).StatusCode);
        }

        Assert.Equal(
            ["groupResults", "groupGrades", "attendance/students", "attendance/groups", "teachingLoad"], seen);
        Assert.Equal(9, all.Count);
    }

    private async Task<int> YearIdAsync()
    {
        await using var context = Database.CreateContext();
        return await context.AcademicYears
            .Where(y => y.StartDate == new DateOnly(2026, 9, 1))
            .Select(y => y.Id)
            .SingleAsync();
    }
}
