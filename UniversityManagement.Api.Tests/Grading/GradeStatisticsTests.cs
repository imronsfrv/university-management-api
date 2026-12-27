using System.Net;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Grading;

[Collection(nameof(DatabaseCollection))]

public class GradeStatisticsTests(TestDatabase database) : GradingApiTest(database)
{
    [Fact]
    public async Task Only_the_last_attempt_of_final_results_counts()
    {
        var course = await CourseAsync();
        var first = await StudentAsync(course.Group.Id);
        var second = await StudentAsync(course.Group.Id);
        var third = await StudentAsync(course.Group.Id);
        var check = await CheckAsync(course);
        await GradeAsync(course.Teacher, check.Id, Mark(first, 2));
        var exam = await ExamAsync(course);
        await CloseAsync(course.Teacher, exam.Id, Mark(first, 5), Mark(second, 2), Absent(third));
        // On the same day, so the attempt decides which result is the last one.
        var retake = await RetakeAsync(course.Teacher, exam.Id, Day);
        await GradeAsync(course.Teacher, retake.Id, Mark(second, 3));
        var query = $"groupId={course.Group.Id}";

        var students = await StatisticsAsync(
            course.Teacher, "students", query + "&sortBy=average&descending=true");
        var group = Assert.Single(await StatisticsAsync(course.Teacher, "groups", query)).Totals;
        var subject = Assert.Single(await StatisticsAsync(course.Teacher, "subjects", query));

        Assert.Equal([first.Id, second.Id, third.Id], students.Select(s => s.Id));
        Assert.Equal([5, 3, null], students.Select(s => s.Totals.Average));
        Assert.Equal(new GradeTotalsDto(1, 0, 1, 0, 0, 0, 1), group);
        Assert.Equal((4, 66.7, 50), (group.Average, group.SuccessPercent, group.QualityPercent));
        Assert.Equal(course.Item.SubjectId, subject.Id);
    }

    [Fact]
    public async Task A_credit_counts_as_passed_but_not_in_the_average()
    {
        var course = await CourseAsync("Зачёт");
        var first = await StudentAsync(course.Group.Id);
        var second = await StudentAsync(course.Group.Id);
        var credit = await ExamAsync(course);
        await GradeAsync(course.Teacher, credit.Id,
            new GradeMarkRequest(first.Id, IsPassed: true), new GradeMarkRequest(second.Id, IsPassed: false));

        var group = Assert.Single(
            await StatisticsAsync(course.Teacher, "groups", $"groupId={course.Group.Id}")).Totals;

        Assert.Equal((1, 1), (group.Passed, group.NotPassed));
        Assert.Equal((null, 50d, null), (group.Average, group.SuccessPercent, group.QualityPercent));
    }

    [Theory]
    [InlineData("name", HttpStatusCode.OK)]
    [InlineData("successPercent", HttpStatusCode.OK)]
    [InlineData("qualityPercent", HttpStatusCode.OK)]
    [InlineData("teacher", HttpStatusCode.BadRequest)]
    public async Task Statistics_are_sorted_by_their_figures(string field, HttpStatusCode expected)
    {
        var admin = await SignInAsync("Admin");

        var response = await admin.GetAsync($"/api/v1/gradeStatistics/students?sortBy={field}");

        Assert.Equal(expected, response.StatusCode);
    }
}
