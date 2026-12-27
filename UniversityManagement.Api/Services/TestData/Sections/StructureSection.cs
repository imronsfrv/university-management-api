using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Entities.Dictionaries;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Structure;
using UniversityManagement.Api.Services.TestData.Model;

namespace UniversityManagement.Api.Services.TestData.Sections;

/// <summary>Dictionaries, the academic calendar, faculties, classrooms and groups.</summary>
public class StructureSection(TestDataSession session, TestUniversity university) : ITestDataSection
{
    private const int BuildingCount = 2;

    // One building: two classrooms on each of three floors.
    private static readonly (string Type, TestClassroomKind Kind, short Capacity)[] Rooms =
    [
        ("Лекционная", TestClassroomKind.Lecture, 120),
        ("Лекционная", TestClassroomKind.Lecture, 80),
        ("Практическая", TestClassroomKind.Practice, 30),
        ("Практическая", TestClassroomKind.Practice, 25),
        ("Компьютерный класс", TestClassroomKind.Lab, 15),
        ("Лаборатория", TestClassroomKind.Lab, 12)
    ];

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        university.CountryIds = await session.CreateNamedAsync<Country>("Страна", 3, cancellationToken);
        university.NationalityIds = await session.CreateNamedAsync<Nationality>("Национальность", 3, cancellationToken);
        university.SubjectIds = await session.CreateNamedAsync<Subject>(
            "Предмет", TestCourses.SubjectCount, cancellationToken);

        await AddYearsAsync(cancellationToken);
        await AddFacultiesAsync(cancellationToken);
        await AddClassroomsAsync(cancellationToken);
        await AddGroupsAsync(cancellationToken);
    }

    private async Task AddYearsAsync(CancellationToken cancellationToken)
    {
        foreach (var year in (int[])[university.Calendar.Year - 1, university.Calendar.Year])
        {
            var yearId = await session.CreateAsync<AcademicYearDto, PageRequest, AcademicYearRequest>(
                new($"{year}/{year + 1}", new DateOnly(year, 9, 1), new DateOnly(year + 1, 8, 31)), cancellationToken);
            for (byte number = 1; number <= 2; number++)
            {
                await session.CreateAsync<SemesterDto, SemesterQuery, SemesterRequest>(
                    new(yearId, number, TestDataCalendar.Start(year, number), TestDataCalendar.End(year, number)),
                    cancellationToken);
            }
        }
    }

    private async Task AddFacultiesAsync(CancellationToken cancellationToken)
    {
        var faculties = new List<int>();
        for (var number = 1; number <= 2; number++)
        {
            var request = new NamedItemRequest($"Факультет{number}");
            faculties.Add((await session.RunAsync((FacultyService service) =>
                service.CreateAsync(request, cancellationToken))).Id);
        }

        university.FacultyIds = faculties;
        for (var number = 1; number <= 4; number++)
        {
            university.DepartmentIds.Add(await session.CreateAsync<DepartmentDto, DepartmentQuery, DepartmentRequest>(
                new($"Кафедра{number}", faculties[(number - 1) / 2]), cancellationToken));
        }

        // The first two belong to Факультет1, the third to Факультет2.
        for (var number = 1; number <= 3; number++)
        {
            university.SpecialtyIds.Add(await session.CreateAsync<SpecialtyDto, SpecialtyQuery, SpecialtyRequest>(
                new($"Шифр{number}", $"Специальность{number}", university.DepartmentIds[number - 1]),
                cancellationToken));
        }
    }

    private async Task AddClassroomsAsync(CancellationToken cancellationToken)
    {
        var types = await session.RunAsync((AppDbContext db) =>
            db.ClassroomTypes.ToDictionaryAsync(t => t.Name, t => t.Id, cancellationToken));

        for (var building = 1; building <= BuildingCount; building++)
        {
            var buildingId = await session.CreateAsync<BuildingDto, PageRequest, BuildingRequest>(
                new($"Корпус{building}", $"Адрес{building}"), cancellationToken);
            for (var index = 0; index < Rooms.Length; index++)
            {
                var room = Rooms[index];
                var floor = index / 2 + 1;
                var number = university.Classrooms.Count + 1;
                var id = await session.CreateAsync<ClassroomDto, ClassroomQuery, ClassroomRequest>(
                    new(floor * 100 + index % 2 + 1, buildingId, types[room.Type], $"Аудитория{number}",
                        (short)floor, room.Capacity, $"Оснащение{number}"),
                    cancellationToken);
                university.Classrooms.Add(new TestClassroom(id, room.Kind));
            }
        }
    }

    private async Task AddGroupsAsync(CancellationToken cancellationToken)
    {
        var levels = await session.RunAsync((AppDbContext db) =>
            db.EducationTypes.ToDictionaryAsync(t => t.Name, t => t.Id, cancellationToken));
        var year = university.Calendar.Year;

        await AddAsync(0, year - 1, StudyForm.FullTime, "Бакалавриат", 2);
        await AddAsync(2, year - 1, StudyForm.FullTime, "Магистратура", 2);
        await AddAsync(0, year, StudyForm.FullTime, "Бакалавриат", 1);
        await AddAsync(0, year, StudyForm.FullTime, "Бакалавриат", 1);
        await AddAsync(1, year, StudyForm.FullTime, "Специалитет", 1);
        await AddAsync(2, year, StudyForm.Mixed, "Бакалавриат", 1);
        await AddAsync(0, year - 4, StudyForm.FullTime, "Бакалавриат", 4, isGraduated: true);

        async Task AddAsync(
            int specialty, int admissionYear, StudyForm form, string level, byte course, bool isGraduated = false)
        {
            var id = await session.CreateAsync<GroupDto, GroupQuery, GroupRequest>(
                new($"Группа{university.Groups.Count + 1}", university.SpecialtyIds[specialty], levels[level], form,
                    course, (short)admissionYear),
                cancellationToken);
            university.Groups.Add(new TestGroup(id, specialty, admissionYear, form, isGraduated));
        }
    }
}
