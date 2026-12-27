using System.Net;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Curricula;

[Collection(nameof(DatabaseCollection))]
public class TeachingLoadTests(TestDatabase database) : CurriculumApiTest(database)
{
    [Fact]
    public async Task The_load_counts_a_stream_once_and_each_subgroup()
    {
        var office = await SignInAsync("AcademicOffice");
        var group = await GroupAsync();
        var second = await SiblingAsync(group);
        var plan = await PlanAsync(office, group);
        var autumn = await ItemAsync(office, plan.Id, Hours(lecture: 30, lab: 16, selfStudy: 60));
        var spring = await ItemAsync(office, plan.Id, Hours(practice: 20), semester: 2);
        var teacher = await TeacherIdAsync(group);
        await AssignAsync(office, autumn.Id, group.Id, teacher, stream: 1);
        await AssignAsync(office, autumn.Id, second.Id, teacher, stream: 1);
        await AssignAsync(office, autumn.Id, group.Id, teacher, LoadType.Lab, subgroup: 1);
        await AssignAsync(office, autumn.Id, group.Id, teacher, LoadType.Lab, subgroup: 2);
        await AssignAsync(office, spring.Id, group.Id, teacher, LoadType.Practice);
        int yearId;
        await using (var context = Database.CreateContext())
        {
            yearId = await context.AcademicYears
                .Where(y => y.StartDate == new DateOnly(2026, 9, 1))
                .Select(y => y.Id)
                .SingleAsync();
        }

        var url = $"teachingLoad?academicYearId={yearId}&teacherId={teacher}";
        var year = Assert.Single(await ListAsync<TeachingLoadDto>(office, url));
        var half = Assert.Single(await ListAsync<TeachingLoadDto>(office, url + "&semesterNumber=2"));
        var client = await TeacherAsync(teacher);
        var own = await ListAsync<TeachingLoadDto>(client, $"teachingLoad?academicYearId={yearId}&pageSize=100");
        var noYear = await office.GetAsync("/api/v1/teachingLoad");

        Assert.Equal(30, year.Hours.Lecture);
        Assert.Equal(32, year.Hours.Lab);
        Assert.Equal(20, year.Hours.Practice);
        Assert.Equal(82, year.Hours.Total);
        Assert.Equal(20, half.Hours.Total);
        Assert.Equal(teacher, Assert.Single(own).TeacherId);
        await ResponseAssert.ProblemAsync(noYear, HttpStatusCode.BadRequest, "validation_failed");
    }
}
