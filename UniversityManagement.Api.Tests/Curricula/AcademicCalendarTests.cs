using System.Net;
using System.Net.Http.Json;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Curricula;

[Collection(nameof(DatabaseCollection))]
public class AcademicCalendarTests(TestDatabase database) : ApiTest(database)
{
    [Fact]
    public async Task Years_do_not_overlap_and_semesters_stay_inside_their_year()
    {
        var client = await SignInAsync("AcademicOffice");
        var request = new AcademicYearRequest(Unique(), Date(2040, 9, 1), Date(2041, 6, 30));
        var year = await PostAsync<AcademicYearDto>(client, "academicYears", request);
        var first = new SemesterRequest(year.Id, 1, Date(2040, 9, 1), Date(2040, 12, 30));
        await PostAsync<SemesterDto>(client, "semesters", first);

        HttpResponseMessage[] wrong =
        [
            await client.PostAsJsonAsync("/api/v1/academicYears",
                new AcademicYearRequest(Unique(), Date(2041, 6, 30), Date(2042, 6, 30))),
            await client.PostAsJsonAsync("/api/v1/semesters",
                new SemesterRequest(year.Id, 2, Date(2041, 2, 1), Date(2041, 7, 1))),
            await client.PostAsJsonAsync("/api/v1/semesters",
                new SemesterRequest(year.Id, 2, Date(2040, 12, 30), Date(2041, 6, 1))),
            await client.PutAsJsonAsync($"/api/v1/academicYears/{year.Id}",
                request with { StartDate = Date(2040, 10, 1) })
        ];
        var second = await PostAsync<SemesterDto>(
            client, "semesters", new SemesterRequest(year.Id, 2, Date(2041, 2, 1), Date(2041, 6, 30)));

        foreach (var response in wrong)
        {
            await ResponseAssert.ProblemAsync(response, HttpStatusCode.BadRequest, "validation_failed");
        }

        Assert.Equal(year.Name, second.AcademicYearName);
        Assert.Equal(2, (await ListAsync<SemesterDto>(client, $"semesters?academicYearId={year.Id}")).Count);
        await ResponseAssert.ProblemAsync(
            await client.DeleteAsync($"/api/v1/academicYears/{year.Id}"), HttpStatusCode.Conflict, "record_in_use");
    }

    private static DateOnly Date(int year, int month, int day) => new(year, month, day);
}
