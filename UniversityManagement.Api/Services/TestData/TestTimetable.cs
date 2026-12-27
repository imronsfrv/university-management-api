using UniversityManagement.Api.Services.TestData.Model;

namespace UniversityManagement.Api.Services.TestData;

/// <summary>
/// Finds a free slot of the week for every class: the first pair of the day on which its groups have the
/// fewest classes, when the groups, the teachers and enough classrooms are free.
/// </summary>
public class TestTimetable(IReadOnlyList<TestClassroom> classrooms)
{
    private const int PairsPerDay = 5;

    private static readonly DayOfWeek[] Days =
        [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday];

    private readonly List<PlacedClass> _placed = [];

    public IReadOnlyList<PlacedClass> Placed => _placed;

    public void Place(WeeklyClass weekly)
    {
        var slot = Days
            .OrderBy(day => _placed.Count(p => p.Day == day && p.Class.GroupIds.Intersect(weekly.GroupIds).Any()))
            .SelectMany(day => Enumerable.Range(1, PairsPerDay).Select(pair => (Day: day, Pair: (byte)pair)))
            .Select(s => (s.Day, s.Pair, Rooms: FreeRooms(weekly, s.Day, s.Pair)))
            .FirstOrDefault(s => s.Rooms is not null);

        _placed.Add(new PlacedClass(weekly, slot.Day, slot.Pair,
            slot.Rooms ?? throw new InvalidOperationException("The test classes do not fit into one week.")));
    }

    /// <summary>The first of the teachers who has nothing in this slot.</summary>
    public int FreeTeacher(IEnumerable<int> teacherIds, PlacedClass placed)
    {
        var busy = At(placed.Day, placed.Pair).SelectMany(TeacherIds).ToHashSet();
        return teacherIds.First(id => !busy.Contains(id));
    }

    /// <returns>Null when the slot does not suit the class.</returns>
    private IReadOnlyList<int>? FreeRooms(WeeklyClass weekly, DayOfWeek day, byte pair)
    {
        var others = At(day, pair).ToList();
        if (others.Any(o => o.Class.GroupIds.Intersect(weekly.GroupIds).Any()
            || TeacherIds(o).Intersect(weekly.Assignments.Select(a => a.TeacherId)).Any()))
        {
            return null;
        }

        var taken = others.SelectMany(o => o.ClassroomIds).ToHashSet();
        var free = classrooms
            .Where(c => c.Kind == weekly.Kind && !taken.Contains(c.Id))
            .Select(c => c.Id)
            .Take(weekly.Assignments.Count)
            .ToList();
        return free.Count == weekly.Assignments.Count ? free : null;
    }

    private IEnumerable<PlacedClass> At(DayOfWeek day, byte pair) =>
        _placed.Where(p => p.Day == day && p.Pair == pair);

    private static IEnumerable<int> TeacherIds(PlacedClass placed) =>
        placed.Class.Assignments.Select(a => a.TeacherId);
}
