using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Curricula;

namespace UniversityManagement.Api.Tests.Curricula;

public class TeachingLoadCalculatorTests
{
    [Fact]
    public void A_stream_counts_once_in_a_semester_with_its_largest_number_of_hours()
    {
        AssignedHours Lecture(int semesterId, int subjectId, byte? stream, short hours) =>
            new(1, semesterId, subjectId, LoadType.Lecture, stream, hours);

        var load = TeachingLoadCalculator.Sum(
        [
            Lecture(1, 1, 1, 30), Lecture(1, 1, 1, 40),
            // Another subject, another semester and a group outside any stream are separate lectures.
            Lecture(1, 2, 1, 10), Lecture(2, 1, 1, 30), Lecture(1, 1, null, 30)
        ]);

        Assert.Equal(110, load.Lecture);
        Assert.Equal(110, load.Total);
    }
}
