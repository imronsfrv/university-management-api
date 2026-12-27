using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Information;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Services.Information;
using UniversityManagement.Api.Services.TestData.Model;

namespace UniversityManagement.Api.Services.TestData.Sections;

/// <summary>The page for everyone: bells, announcements and normative documents.</summary>
public class InformationSection(TestDataSession session, TestUniversity university) : ITestDataSection
{
    private static readonly TimeSpan PairLength = TimeSpan.FromMinutes(90);

    /// <summary>Breaks are 15 minutes, lunch is from 13 to 14.</summary>
    private static readonly TimeOnly[] Starts = [new(8, 0), new(9, 45), new(11, 30), new(14, 0), new(15, 45)];

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        foreach (var (index, start) in Starts.Index())
        {
            await session.CreateAsync<BellDto, PageRequest, BellRequest>(
                new((byte)(index + 1), start, start.Add(PairLength)), cancellationToken);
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
