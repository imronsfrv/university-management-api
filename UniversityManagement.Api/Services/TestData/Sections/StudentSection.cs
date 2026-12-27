using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Students;
using UniversityManagement.Api.Services.TestData.Model;

namespace UniversityManagement.Api.Services.TestData.Sections;

/// <summary>Students with their parents and documents, and the orders about them.</summary>
public class StudentSection(TestDataSession session, TestUniversity university) : ITestDataSection
{
    public const int GoodStudent = 1;
    public const int WeakStudent = 2;

    private const int PerGroup = 12;
    private const int Graduates = 3;
    private const int WithScan = 10;

    private int _orders;

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        foreach (var group in university.Groups)
        {
            var enrolledOn = new DateOnly(group.AdmissionYear, 9, 1);
            session.Clock.MoveTo(enrolledOn);
            for (var count = 0; count < (group.IsGraduated ? Graduates : PerGroup); count++)
            {
                await AddAsync(group, enrolledOn, cancellationToken);
            }
        }

        await AddOrdersAsync(cancellationToken);
    }

    private async Task AddAsync(TestGroup group, DateOnly enrolledOn, CancellationToken cancellationToken)
    {
        var number = university.StudentIds.Count + 1;
        var request = Student(number, group, enrolledOn);
        var id = await session.RunAsync((StudentCommandService service) =>
            service.RegisterAsync(request, cancellationToken));
        university.StudentIds.Add(id);
        group.StudentIds.Add(id);
        university.Levels[id] = number switch
        {
            GoodStudent => 4.8,
            WeakStudent => 2.1,
            _ => 3 + university.Random.NextDouble() * 1.8
        };

        await AddParentAsync(id, number * 2 - 1, cancellationToken);
        if (number % 2 == 1)
        {
            await AddParentAsync(id, number * 2, cancellationToken);
        }

        var document = new StudentDocumentForm
        {
            StudentId = id,
            DocumentType = $"ВидДокумента{number % 2 + 1}",
            Series = $"Серия{number}",
            Number = $"Номер{number}",
            IssuedOn = enrolledOn.AddDays(-number * 10),
            IssuedBy = $"КемВыдан{number}",
            Institution = $"УчебноеЗаведение{number}",
            File = number <= WithScan ? TestScan.Create($"ДокументСтудента{number}") : null
        };
        await session.RunAsync((StudentDocumentCommandService service) =>
            service.CreateAsync(document, cancellationToken));

        if (number % 15 == 0)
        {
            await session.RunAsync((StudentSensitiveService service) =>
                service.UpdateAsync(id, new StudentSensitiveDto(number % 2 == 0, number % 2 == 1), cancellationToken));
        }
    }

    private RegisterStudentRequest Student(int number, TestGroup group, DateOnly enrolledOn) => new()
    {
        LastName = $"Студент{number}",
        FirstName = $"Имя{number}",
        MiddleName = number % 10 == 0 ? null : $"Отчество{number}",
        BirthDate = new DateOnly(group.AdmissionYear - 18, 1, 1).AddDays(number * 4),
        Gender = number % 3 == 0 ? Gender.Female : Gender.Male,
        NationalityId = university.NationalityIds[number % university.NationalityIds.Count],
        CitizenshipCountryId = university.CountryIds[number % university.CountryIds.Count],
        BirthCountryId = university.CountryIds[number / 2 % university.CountryIds.Count],
        Region = $"Область{number % 4 + 1}",
        City = $"Город{number % 6 + 1}",
        Address = $"Адрес{number}",
        Phone = $"000-02-{number:00}",
        Email = $"student{number}@example.com",
        Education = $"Образование{number % 3 + 1}",
        IsMilitaryLiable = number % 3 != 0,
        GroupId = group.Id,
        OrderNumber = NextOrder(),
        Date = enrolledOn
    };

    private Task<int> AddParentAsync(int studentId, int number, CancellationToken cancellationToken) =>
        session.CreateAsync<StudentParentDto, StudentParentQuery, StudentParentRequest>(
            new(studentId, $"Родитель{number}", $"Имя{number}", $"Отчество{number}",
                $"Родство{(number + 1) % 2 + 1}", $"Адрес{number}", $"000-03-{number:000}",
                $"parent{number}@example.com"),
            cancellationToken);

    /// <summary>
    /// One student for every kind of order. All but the transfer are of the last academic year, so that
    /// they are in the past on any day.
    /// </summary>
    private async Task AddOrdersAsync(CancellationToken cancellationToken)
    {
        var year = university.Calendar.Year;
        var (first, second, third, fourth) =
            (university.Groups[0], university.Groups[1], university.Groups[2], university.Groups[3]);

        await OrderAsync(first.StudentIds[^3], StudentMovementType.AcademicLeave, new DateOnly(year, 3, 1));
        await OrderAsync(first.StudentIds[^2], StudentMovementType.Expelled, new DateOnly(year, 2, 15));
        await OrderAsync(first.StudentIds[^1], StudentMovementType.Expelled, new DateOnly(year, 2, 15));
        await OrderAsync(first.StudentIds[^1], StudentMovementType.Reinstated, new DateOnly(year, 9, 1), first.Id);
        await OrderAsync(second.StudentIds[^1], StudentMovementType.AcademicLeave, new DateOnly(year - 1, 11, 1));
        await OrderAsync(second.StudentIds[^1], StudentMovementType.ReturnedFromLeave, new DateOnly(year, 3, 1));

        var transfer = new DateOnly(year, 9, 15);
        await OrderAsync(third.StudentIds[^1], StudentMovementType.Transferred,
            transfer < university.Calendar.Today ? transfer : university.Calendar.Today, fourth.Id);

        foreach (var graduate in university.Groups.Single(g => g.IsGraduated).StudentIds)
        {
            await OrderAsync(graduate, StudentMovementType.Graduated, new DateOnly(year, 6, 30));
        }

        async Task OrderAsync(int studentId, StudentMovementType type, DateOnly date, int? groupId = null)
        {
            session.Clock.MoveTo(date);
            var request = new StudentMovementRequest
            {
                StudentId = studentId,
                Type = type,
                OrderNumber = NextOrder(),
                Date = date,
                Reason = $"Причина{_orders}",
                GroupId = groupId
            };
            await session.RunAsync((StudentMovementCommandService service) =>
                service.CreateAsync(request, cancellationToken));
        }
    }

    private string NextOrder() => $"Приказ{++_orders}";
}
