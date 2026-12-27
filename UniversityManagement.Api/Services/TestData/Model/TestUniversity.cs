namespace UniversityManagement.Api.Services.TestData.Model;

/// <summary>What has been created so far: each part of the test data builds on the ones before it.</summary>
public class TestUniversity(TestDataCalendar calendar)
{
    public TestDataCalendar Calendar { get; } = calendar;

    // Always the same numbers, so that the same day gives the same data.
    public Random Random { get; } = new(2026);

    public IReadOnlyList<int> CountryIds { get; set; } = [];
    public IReadOnlyList<int> NationalityIds { get; set; } = [];
    public IReadOnlyList<int> SubjectIds { get; set; } = [];
    public IReadOnlyList<int> FacultyIds { get; set; } = [];
    public List<int> DepartmentIds { get; } = [];
    public List<int> SpecialtyIds { get; } = [];
    public List<TestClassroom> Classrooms { get; } = [];
    public List<TestGroup> Groups { get; } = [];
    public List<int> TeacherIds { get; } = [];

    /// <summary>In the order of their numbers: the first one is Студент1.</summary>
    public List<int> StudentIds { get; } = [];

    /// <summary>How well each student studies, from 2 to 5.</summary>
    public Dictionary<int, double> Levels { get; } = [];

    public List<TestAssignment> Assignments { get; } = [];

    public IEnumerable<TestGroup> StudyingGroups => Groups.Where(g => !g.IsGraduated);
}
