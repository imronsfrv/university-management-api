using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Students;

/// <summary>
/// Reading students. The list holds short cards only; the personal data of a single student is read
/// separately, and only by those it is covered for.
/// </summary>
public class StudentService(AppDbContext db, ICurrentAccess current, StudentScope scope)
    : ReadService<Student, StudentDto, StudentQuery>(db)
{
    protected override Expression<Func<Student, StudentDto>> Projection => s => new StudentDto(
        s.Id,
        s.LastName,
        s.FirstName,
        s.MiddleName,
        s.StatusId,
        s.Status.Name,
        s.Enrollments.OrderByDescending(e => e.Id)
            .Select(e => new StudentGroupDto(
                e.GroupId,
                e.Group.Name,
                e.Group.Course,
                e.Group.StudyForm,
                e.Group.SpecialtyId,
                e.Group.Specialty.Name,
                e.Group.Specialty.Department.FacultyId,
                e.Group.Specialty.Department.Faculty.Name))
            .FirstOrDefault(),
        s.Phone,
        s.Email);

    protected override SortMap<Student> Sorting { get; } = new SortMap<Student>(defaultSort: "name")
        .Add("name", s => s.LastName + " " + s.FirstName + " " + s.MiddleName)
        .Add("statusName", s => s.Status.Name)
        .Add("groupName", s => s.Enrollments.OrderByDescending(e => e.Id).Select(e => e.Group.Name).FirstOrDefault());

    protected override IQueryable<Student> Scope(IQueryable<Student> query) =>
        scope.Limit(query, current.Granted!, withTaught: true);

    protected override IQueryable<Student> Filter(IQueryable<Student> query, StudentQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(s => (s.LastName + " " + s.FirstName + " " + s.MiddleName).Contains(search));
        }

        if (request.StatusId is { } statusId)
        {
            query = query.Where(s => s.StatusId == statusId);
        }

        if (request.GroupId is { } groupId)
        {
            query = query.Where(s => s.Enrollments.OrderByDescending(e => e.Id).Take(1)
                .Any(e => e.GroupId == groupId));
        }

        if (request.FacultyId is { } facultyId)
        {
            query = query.Where(s => s.Enrollments.OrderByDescending(e => e.Id).Take(1)
                .Any(e => e.Group.Specialty.Department.FacultyId == facultyId));
        }

        if (request.SpecialtyId is { } specialtyId)
        {
            query = query.Where(s => s.Enrollments.OrderByDescending(e => e.Id).Take(1)
                .Any(e => e.Group.SpecialtyId == specialtyId));
        }

        if (request.Course is { } course)
        {
            query = query.Where(s => s.Enrollments.OrderByDescending(e => e.Id).Take(1)
                .Any(e => e.Group.Course == course));
        }

        return request.StudyForm is { } studyForm
            ? query.Where(s => s.Enrollments.OrderByDescending(e => e.Id).Take(1)
                .Any(e => e.Group.StudyForm == studyForm))
            : query;
    }

    protected override async Task<IReadOnlyList<StudentDto>> CompleteAsync(
        IReadOnlyList<StudentDto> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(i => i.Id).ToList();
        var editable = await scope.CoveredAsync(PermissionNames.StudentsManage, ids, cancellationToken);

        // A student with more than the enrollment order has a history, which is not deleted.
        var withHistory = await Db.StudentMovements
            .Where(m => ids.Contains(m.StudentId))
            .GroupBy(m => m.StudentId)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToListAsync(cancellationToken);

        return items
            .Select(i => editable.Contains(i.Id)
                ? i with { Actions = new RecordActionsDto(true, !withHistory.Contains(i.Id)) }
                : i)
            .ToList();
    }

    protected override async Task<StudentDto> CompleteDetailsAsync(
        StudentDto item, CancellationToken cancellationToken)
    {
        var access = await AccessAsync(item.Id, cancellationToken);
        return item with
        {
            Access = access,
            Personal = access.CanReadFullCard ? await PersonalAsync(item.Id, cancellationToken) : null
        };
    }

    private async Task<StudentAccessDto> AccessAsync(int id, CancellationToken cancellationToken)
    {
        async Task<bool> Covers(string permission) =>
            (await scope.CoveredAsync(permission, [id], cancellationToken)).Contains(id);

        var canReadPhoto = await Covers(PermissionNames.StudentsPhotoRead);
        bool? hasPhoto = canReadPhoto
            ? await Db.Students.AnyAsync(s => s.Id == id && s.Photo != null, cancellationToken)
            : null;

        IReadOnlyList<Enums.StudentMovementType> movements = [];
        if (await Covers(PermissionNames.StudentsManage))
        {
            var status = await Db.Students.Where(s => s.Id == id).Select(s => s.Status.Key)
                .FirstAsync(cancellationToken);
            movements = StudentMovementRules.AllowedFor(status);
        }

        return new StudentAccessDto(
            await Covers(PermissionNames.StudentsRead),
            await Covers(PermissionNames.StudentsSensitiveRead),
            await Covers(PermissionNames.StudentsSensitiveManage),
            await Covers(PermissionNames.StudentsDocumentsRead),
            await Covers(PermissionNames.StudentsDocumentsManage),
            canReadPhoto,
            await Covers(PermissionNames.StudentsPhotoManage),
            hasPhoto,
            movements);
    }

    private Task<StudentPersonalDto> PersonalAsync(int id, CancellationToken cancellationToken) =>
        Db.Students
            .Where(s => s.Id == id)
            .Select(s => new StudentPersonalDto(
                s.BirthDate,
                s.Gender,
                s.NationalityId,
                s.Nationality!.Name,
                s.CitizenshipCountryId,
                s.CitizenshipCountry!.Name,
                s.BirthCountryId,
                s.BirthCountry!.Name,
                s.Region,
                s.City,
                s.District,
                s.VillageCouncil,
                s.Village,
                s.Address,
                s.Education,
                s.IsMilitaryLiable,
                s.MilitaryBranch,
                s.MilitaryUnit,
                s.MilitaryRank,
                s.MaritalStatus,
                s.ChildrenCount))
            .FirstAsync(cancellationToken);
}
