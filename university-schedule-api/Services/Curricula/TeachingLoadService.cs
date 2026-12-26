using Microsoft.EntityFrameworkCore;
using university_schedule_api.Data;
using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Curricula;
using university_schedule_api.Entities.Teachers;
using university_schedule_api.Extensions;
using university_schedule_api.Services.Common;
using university_schedule_api.Services.Teachers;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Services.Curricula;

/// <summary>
/// The planned load of teachers for an academic year. The permission picks the teachers
/// (<see cref="TeacherScope"/>); of each of them the whole load is counted.
/// </summary>
public class TeachingLoadService(AppDbContext db, TeacherScope scope)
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

        var page = await Sorting.Apply(Filter(scope.Granted.AsNoTracking(), request), request)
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

        var hours = await HoursAsync(
            page.Items.Select(t => t.TeacherId).ToList(), yearId, request.SemesterNumber, cancellationToken);

        return page with
        {
            Items = page.Items
                .Select(t => t with { Hours = TeachingLoadCalculator.Sum(hours[t.TeacherId].ToList()) })
                .ToList()
        };
    }

    private static IQueryable<Teacher> Filter(IQueryable<Teacher> query, TeachingLoadQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(t => (t.LastName + " " + t.FirstName + " " + t.MiddleName).Contains(search));
        }

        if (request.FacultyId is { } facultyId)
        {
            query = query.Where(t => t.Department.FacultyId == facultyId);
        }

        if (request.DepartmentId is { } departmentId)
        {
            query = query.Where(t => t.DepartmentId == departmentId);
        }

        return request.TeacherId is { } teacherId ? query.Where(t => t.Id == teacherId) : query;
    }

    private async Task<ILookup<int, AssignedHours>> HoursAsync(
        List<int> teacherIds, int yearId, byte? semesterNumber, CancellationToken cancellationToken)
    {
        var rows = await db.TeachingAssignments.AsNoTracking()
            .Where(a => teacherIds.Contains(a.TeacherId)
                && a.Semester.AcademicYearId == yearId
                && (semesterNumber == null || a.Semester.Number == semesterNumber))
            .Select(a => new AssignedHours(
                a.TeacherId,
                a.SemesterId,
                a.CurriculumItem.SubjectId,
                a.LoadType,
                a.Stream,
                new CurriculumHours(
                    a.CurriculumItem.LectureHours,
                    a.CurriculumItem.PracticeHours,
                    a.CurriculumItem.SeminarHours,
                    a.CurriculumItem.LabHours,
                    a.CurriculumItem.ConsultationHours,
                    a.CurriculumItem.CreditHours,
                    a.CurriculumItem.ExamHours,
                    a.CurriculumItem.RatingHours,
                    a.CurriculumItem.OtherHours,
                    a.CurriculumItem.SelfStudyHours).Of(a.LoadType)))
            .ToListAsync(cancellationToken);

        return rows.ToLookup(r => r.TeacherId);
    }
}
