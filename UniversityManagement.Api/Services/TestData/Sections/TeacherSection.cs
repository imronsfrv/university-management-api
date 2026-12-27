using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Teachers;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Teachers;
using UniversityManagement.Api.Services.TestData.Model;

namespace UniversityManagement.Api.Services.TestData.Sections;

/// <summary>Teachers, three at each department, with their documents.</summary>
public class TeacherSection(TestDataSession session, TestUniversity university) : ITestDataSection
{
    private const int TeacherCount = 12;
    private const int WithScan = 3;
    private static readonly decimal[] Rates = [1m, 0.5m, 1.5m, 1m, 0.75m];

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        var positions = await session.RunAsync((AppDbContext db) =>
            db.Positions.OrderBy(p => p.Id).Select(p => p.Id).ToListAsync(cancellationToken));

        for (var number = 1; number <= TeacherCount; number++)
        {
            var id = await session.CreateAsync<TeacherDto, TeacherQuery, TeacherRequest>(
                Teacher(number, positions[(number - 1) % positions.Count]), cancellationToken);
            university.TeacherIds.Add(id);

            var document = new TeacherDocumentForm
            {
                TeacherId = id,
                DocumentType = "ВидДокумента1",
                Series = $"Серия{number}",
                Number = $"Номер{number}",
                IssuedOn = new DateOnly(2005 + number, number, number),
                IssuedBy = $"КемВыдан{number}",
                Institution = $"УчебноеЗаведение{number}",
                File = number <= WithScan ? TestScan.Create($"ДокументПреподавателя{number}") : null
            };
            await session.RunAsync((TeacherDocumentCommandService service) =>
                service.CreateAsync(document, cancellationToken));
        }
    }

    private TeacherRequest Teacher(int number, int positionId) => new()
    {
        LastName = $"Преподаватель{number}",
        FirstName = $"Имя{number}",
        MiddleName = $"Отчество{number}",
        BirthDate = new DateOnly(1960 + number * 2, number, number + 10),
        Gender = number % 2 == 0 ? Gender.Female : Gender.Male,
        NationalityId = university.NationalityIds[number % university.NationalityIds.Count],
        Address = $"Адрес{number}",
        Phone = $"000-01-{number:00}",
        Email = $"teacher{number}@example.com",
        ChildrenCount = (short)(number % 4),
        DepartmentId = university.DepartmentIds[(number - 1) / 3],
        PositionId = positionId,
        Rate = Rates[number % Rates.Length],
        Specialization = $"Специализация{number}",
        AcademicDegree = number % 3 == 0 ? null : $"Степень{number}",
        AcademicTitle = number % 3 == 0 ? null : $"Звание{number}"
    };
}
