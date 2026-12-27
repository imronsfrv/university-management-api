using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.TestData.Model;

namespace UniversityManagement.Api.Services.TestData.Sections;

/// <summary>The same week repeated over the weeks around today, with two replacements of a teacher.</summary>
public class ScheduleSection(TestDataSession session, TestUniversity university) : ITestDataSection
{
    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        var calendar = university.Calendar;
        session.Clock.MoveTo(TestDataCalendar.Start(calendar.Year, calendar.CurrentNumber));

        var timetable = new TestTimetable(university.Classrooms);
        // The common lectures and the subgroups are harder to place, so they go first.
        foreach (var weekly in Classes().OrderByDescending(c => c.GroupIds.Count + c.Assignments.Count).ToList())
        {
            timetable.Place(weekly);
        }

        // The days with a replacement: about a week ago and in a week.
        var replaced = new HashSet<DateOnly>
        {
            WorkingDay(calendar.ScheduleFrom.AddDays(21)),
            WorkingDay(calendar.ScheduleFrom.AddDays(35))
        };

        for (var date = calendar.ScheduleFrom; date <= calendar.ScheduleTo; date = date.AddDays(1))
        {
            foreach (var placed in timetable.Placed.Where(p => p.Day == date.DayOfWeek).OrderBy(p => p.Pair))
            {
                int? substitute = placed.Class.GroupIds.Count == 1 && replaced.Remove(date)
                    ? timetable.FreeTeacher(university.TeacherIds, placed)
                    : null;
                foreach (var (assignment, classroomId) in placed.Class.Assignments.Zip(placed.ClassroomIds))
                {
                    await session.CreateAsync<ScheduleEntryDto, ScheduleEntryQuery, ScheduleEntryRequest>(
                        new(assignment.Id, date, placed.Pair, classroomId,
                            assignment == placed.Class.Assignments[0] ? substitute : null),
                        cancellationToken);
                }
            }
        }
    }

    private IEnumerable<WeeklyClass> Classes()
    {
        var current = university.Assignments.Where(a =>
            a.PlanSemester == university.Calendar.PlanSemester(a.Group.AdmissionYear)
            && a.LoadType is not (LoadType.Exam or LoadType.Credit));

        return current
            .GroupBy(a => (a.Course, a.LoadType, a.Stream, GroupId: a.Stream is null ? a.Group.Id : 0))
            .Select(g => new WeeklyClass(
                g.Key.Stream is null ? g.ToList() : [g.First()],
                g.Select(a => a.Group.Id).Distinct().ToList(),
                g.Key.LoadType switch
                {
                    LoadType.Lecture => TestClassroomKind.Lecture,
                    LoadType.Lab => TestClassroomKind.Lab,
                    _ => TestClassroomKind.Practice
                }));
    }

    private static DateOnly WorkingDay(DateOnly date) => date.DayOfWeek switch
    {
        DayOfWeek.Saturday => date.AddDays(2),
        DayOfWeek.Sunday => date.AddDays(1),
        _ => date
    };
}
