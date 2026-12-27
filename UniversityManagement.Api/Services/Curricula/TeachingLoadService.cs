using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Entities.Teachers;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Teachers;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Curricula;

/// <summary>
/// The planned load of teachers for an academic year. The permission picks the teachers
/// (<see cref="TeacherScope"/>); of each of them the whole load is counted.
/// </summary>
public class TeachingLoadService(AppDbContext db, TeacherScope scope, PlannedHours planned)
{
    private static readonly SortMap<Teacher> Sorting = new SortMap<Teacher>(defaultSort: "name")
        .Add("name", t => t.LastName + " " + t.FirstName + " " + t.MiddleName)
        .Add("departmentName", t => t.Department.Name)
        .Add("rate", t => t.Rate);

    public async Task<PagedResult<TeachingLoadDto>> GetPageAsync(
        TeachingLoadQuery request, CancellationToken cancellationToken)
    {
        if (request.AcademicYearId is not { } yearId)
        {
            throw FieldError.For("AcademicYearId", "Укажите учебный год");
        }

        if (request.SemesterNumber is < 1 or > 2)
        {
            throw FieldError.For("SemesterNumber", "Номер семестра: 1 или 2");
        }

        var page = await Sorting.Apply(Search(scope.Granted.AsNoTracking(), request), request)
            .ToPagedResultAsync(
                request,
                t => new TeachingLoadDto(
                    t.Id,
                    (t.LastName + " " + t.FirstName + " " + t.MiddleName).Trim(),
                    t.DepartmentId,
                    t.Department.Name,
                    t.Position.Name,
                    t.Rate,
                    null!),
                cancellationToken);

        var ids = page.Items.Select(t => t.TeacherId).ToList();
        var hours = await planned.OfAsync(
            db.Teachers.Where(t => ids.Contains(t.Id)), yearId, request.SemesterNumber, cancellationToken);

        return page with
        {
            Items = page.Items
                .Select(t => t with { Hours = hours[t.TeacherId] })
                .ToList()
        };
    }

    private static IQueryable<Teacher> Search(IQueryable<Teacher> query, TeachingLoadQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(t => (t.LastName + " " + t.FirstName + " " + t.MiddleName).Contains(search));
        }

        return query.Matching(request.FacultyId, request.DepartmentId, request.TeacherId);
    }
}
