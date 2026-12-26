using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Information;
using university_schedule_api.DTOs.Schedule;
using university_schedule_api.Services.Information;
using university_schedule_api.Services.TestData.Model;

namespace university_schedule_api.Services.TestData.Sections;

/// <summary>The page for everyone: bells, announcements and normative documents.</summary>
public class InformationSection(TestDataSession session, TestUniversity university) : ITestDataSection
{
    private const int PairCount = 6;
    private static readonly TimeOnly FirstPair = new(8, 0);
    private static readonly TimeSpan PairLength = TimeSpan.FromMinutes(90);
    private static readonly TimeSpan PairWithBreak = TimeSpan.FromMinutes(100);

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        for (byte pair = 1; pair <= PairCount; pair++)
        {
            var start = FirstPair.Add(PairWithBreak * (pair - 1));
            await session.CreateAsync<BellDto, PageRequest, BellRequest>(
                new(pair, start, start.Add(PairLength)), cancellationToken);
        }

        for (var number = 1; number <= 3; number++)
        {
            session.Clock.MoveTo(university.Calendar.Today.AddDays(-7 * (4 - number)));
            await session.CreateAsync<AnnouncementDto, PageRequest, AnnouncementRequest>(
                new($"Объявление{number}", $"Текст объявления {number}"), cancellationToken);
        }

        for (var number = 1; number <= 2; number++)
        {
            var form = new NormativeDocumentForm
            {
                Title = $"Документ{number}",
                Description = $"Описание документа {number}",
                File = TestScan.Create($"Документ{number}")
            };
            await session.RunAsync((NormativeDocumentCommandService service) =>
                service.CreateAsync(form, cancellationToken));
        }
    }
}
