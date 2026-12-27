using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.TestData.Model;

/// <summary>What one of the subjects of a semester consists of.</summary>
/// <param name="ControlForm">The name in the dictionary of control forms.</param>
/// <param name="Control">The hours of the exam or the credit.</param>
/// <param name="Classes">What goes into the schedule, once a week each.</param>
public record TestCourse(string ControlForm, LoadType Control, IReadOnlyList<LoadType> Classes, short SelfStudy)
{
    // One pair a week over 16 weeks.
    private const short ClassHours = 32;
    private const short ControlHours = 2;

    public CurriculumHours Hours => new(
        HoursOf(LoadType.Lecture),
        HoursOf(LoadType.Practice),
        HoursOf(LoadType.Seminar),
        HoursOf(LoadType.Lab),
        Consultation: 0,
        HoursOf(LoadType.Credit),
        HoursOf(LoadType.Exam),
        Rating: 0,
        Other: 0,
        SelfStudy);

    private short HoursOf(LoadType type) =>
        Classes.Contains(type) ? ClassHours : type == Control ? ControlHours : (short)0;
}
