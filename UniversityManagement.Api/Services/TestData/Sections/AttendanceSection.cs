using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Attendances;
using UniversityManagement.Api.Services.TestData.Model;

namespace UniversityManagement.Api.Services.TestData.Sections;

/// <summary>
/// The held pairs and their journals. The last few are left for the user: some without marks, some not
/// even recorded as held.
/// </summary>
public class AttendanceSection(TestDataSession session, TestUniversity university) : ITestDataSection
{
    private const int NotRecorded = 2;
    private const int NotMarked = 3;

    private int _reasons;

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        var pairs = await PastPairsAsync(cancellationToken);
        var topics = new Dictionary<int, int>();
        for (var index = 0; index < pairs.Count - NotRecorded; index++)
        {
            var pair = pairs[index];
            var topic = topics[pair.AssignmentId] = topics.GetValueOrDefault(pair.AssignmentId) + 1;
            session.Clock.MoveTo(pair.Date);

            // A common lecture is recorded for all its groups at once.
            await session.CreateAsync<LessonDto, LessonQuery, LessonRequest>(
                new(pair.EntryIds[0], $"Тема{topic}"), cancellationToken);
            if (index >= pairs.Count - NotRecorded - NotMarked)
            {
                continue;
            }

            var lessonIds = await session.RunAsync((AppDbContext db) => db.Lessons
                .Where(l => pair.EntryIds.Contains(l.ScheduleEntryId))
                .Select(l => l.Id)
                .ToListAsync(cancellationToken));
            foreach (var lessonId in lessonIds)
            {
                await MarkAsync(lessonId, cancellationToken);
            }
        }
    }

    private async Task<IReadOnlyList<PastPair>> PastPairsAsync(CancellationToken cancellationToken)
    {
        var today = university.Calendar.Today;
        var entries = await session.RunAsync((AppDbContext db) => db.ScheduleEntries
            .Where(e => e.Date < today)
            .Select(e => new { e.Id, e.Date, e.PairNumber, e.ClassroomId, e.TeachingAssignmentId })
            .ToListAsync(cancellationToken));

        return entries
            .GroupBy(e => (e.Date, e.PairNumber, e.ClassroomId))
            .OrderBy(g => g.Key)
            .Select(g => new PastPair(g.Key.Date, g.Min(e => e.TeachingAssignmentId), g.Select(e => e.Id).ToList()))
            .ToList();
    }

    private async Task MarkAsync(int lessonId, CancellationToken cancellationToken)
    {
        var sheet = await session.RunAsync((AttendanceSheetService service) =>
            service.GetAsync(lessonId, cancellationToken));
        var marks = sheet.Students.Select(row => Mark(row.StudentId)).ToList();
        await session.RunAsync((AttendanceSheetService service) =>
            service.SaveAsync(lessonId, new AttendanceSheetRequest(marks), cancellationToken));
    }

    /// <summary>Those who study better also miss less.</summary>
    private AttendanceMarkRequest Mark(int studentId)
    {
        var luck = university.Random.NextDouble() + (university.Levels[studentId] - 4) * 0.12;
        return luck switch
        {
            > 0.18 => new AttendanceMarkRequest(studentId, AttendanceStatus.Present),
            > 0.12 => new AttendanceMarkRequest(studentId, AttendanceStatus.Late),
            > 0.06 => new AttendanceMarkRequest(studentId, AttendanceStatus.Excused, $"Причина{_reasons++ % 5 + 1}"),
            _ => new AttendanceMarkRequest(studentId, AttendanceStatus.Absent)
        };
    }

    private sealed record PastPair(DateOnly Date, int AssignmentId, List<int> EntryIds);
}
