using System.Net;
using System.Net.Http.Json;
using UniversityManagement.Api.DTOs.Information;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Tests.Infrastructure;

namespace UniversityManagement.Api.Tests.Information;

[Collection(nameof(DatabaseCollection))]
public class BellsAndAnnouncementsTests(TestDatabase database) : ApiTest(database)
{
    // The only test that creates bells: there is one schedule of bells for the whole university.
    [Fact]
    public async Task Bells_follow_each_other_and_are_read_by_everyone()
    {
        var office = await SignInAsync("AcademicOffice");
        var nobody = await SignInAsync();
        await PostAsync<BellDto>(office, "bells", new BellRequest(2, Time(9, 45), Time(11, 15)));
        await PostAsync<BellDto>(office, "bells", new BellRequest(1, Time(8, 0), Time(9, 30)));

        var overlapping = await office.PostAsJsonAsync("/api/v1/bells", new BellRequest(3, Time(11, 0), Time(12, 0)));
        var outOfOrder = await office.PostAsJsonAsync("/api/v1/bells", new BellRequest(3, Time(7, 0), Time(7, 30)));
        var sameNumber = await office.PostAsJsonAsync("/api/v1/bells", new BellRequest(1, Time(8, 0), Time(9, 0)));
        var sixth = await office.PostAsJsonAsync("/api/v1/bells", new BellRequest(6, Time(17, 20), Time(18, 50)));
        var forbidden = await nobody.PostAsJsonAsync("/api/v1/bells", new BellRequest(4, Time(15, 0), Time(16, 0)));

        Assert.Equal([1, 2], (await ListAsync<BellDto>(nobody, "bells")).Select(b => (int)b.PairNumber));
        await ResponseAssert.ProblemAsync(overlapping, HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(outOfOrder, HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(sixth, HttpStatusCode.BadRequest, "validation_failed");
        await ResponseAssert.ProblemAsync(sameNumber, HttpStatusCode.Conflict, "already_exists");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Api.Client.GetAsync("/api/v1/bells")).StatusCode);
    }

    [Fact]
    public async Task Announcements_are_read_by_everyone_newest_first()
    {
        var office = await SignInAsync("AcademicOffice");
        var dean = await SignInAsync("DeanOffice", (await TestStructure.CreateGroupAsync(Database)).Specialty.Department.FacultyId);
        var mark = Unique();
        await PostAsync<AnnouncementDto>(office, "announcements", new AnnouncementRequest($"{mark} 1", "Текст"));
        await PostAsync<AnnouncementDto>(office, "announcements", new AnnouncementRequest($"{mark} 2", "Текст"));

        var listed = await ListAsync<AnnouncementDto>(await SignInAsync(), $"announcements?search={mark}");
        var forbidden = await dean.PostAsJsonAsync("/api/v1/announcements", new AnnouncementRequest("a", "b"));

        Assert.Equal([$"{mark} 2", $"{mark} 1"], listed.Select(a => a.Title));
        Assert.False(listed[0].Actions.CanEdit);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private static TimeOnly Time(int hour, int minute) => new(hour, minute);
}
