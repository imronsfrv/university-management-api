using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.TestData.Model;

/// <summary>The five subjects of every semester and which subject of the dictionary each of them is.</summary>
public static class TestCourses
{
    public const string Exam = "Экзамен";
    public const string Credit = "Зачёт";
    public const string GradedCredit = "Дифференцированный зачёт";

    public const int SubjectCount = 20;

    /// <summary>The first of the five: its lecture is given to several groups at once.</summary>
    public const int StreamCourse = 0;

    /// <summary>The one with a coursework in the second semester of each year.</summary>
    public const int CourseworkCourse = 3;

    // The first subjects of the dictionary are taught at every specialty, two in a semester.
    private const int CommonPerSemester = 2;
    private const int CommonCount = 8;

    public static IReadOnlyList<TestCourse> All { get; } =
    [
        new(Exam, LoadType.Exam, [LoadType.Lecture, LoadType.Practice], 60),
        new(Exam, LoadType.Exam, [LoadType.Lecture, LoadType.Seminar], 50),
        new(Credit, LoadType.Credit, [LoadType.Lecture, LoadType.Lab], 40),
        new(GradedCredit, LoadType.Credit, [LoadType.Lecture, LoadType.Practice], 70),
        new(Credit, LoadType.Credit, [LoadType.Practice], 30)
    ];

    public static bool HasCoursework(int course, int planSemester) =>
        course == CourseworkCourse && planSemester % 2 == 0;

    /// <summary>The place in the dictionary, from 0.</summary>
    public static int Subject(int specialty, int planSemester, int course) => course < CommonPerSemester
        ? (planSemester - 1) * CommonPerSemester + course
        : CommonCount + ((planSemester - 1) * (All.Count - CommonPerSemester) + course - CommonPerSemester
            + specialty * 4) % (SubjectCount - CommonCount);
}
