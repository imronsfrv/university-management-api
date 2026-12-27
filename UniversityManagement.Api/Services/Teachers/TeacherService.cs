using System.Linq.Expressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Teachers;
using UniversityManagement.Api.Entities.Teachers;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Teachers;

/// <summary>
/// The list holds work cards only; the personal data of a single teacher is read by the teacher and
/// by those who may change it.
/// </summary>
public class TeacherService(
    AppDbContext db, IValidator<TeacherRequest> validator, ICurrentAccess current, TeacherScope scope)
    : ResourceService<Teacher, TeacherDto, TeacherQuery, TeacherRequest>(db, validator, current)
{
    protected override string ManagePermission => PermissionNames.TeachersManage;

    protected override Expression<Func<Teacher, TeacherDto>> Projection => t => new TeacherDto(
        t.Id,
        t.LastName,
        t.FirstName,
        t.MiddleName,
        t.DepartmentId,
        t.Department.Name,
        t.Department.FacultyId,
        t.Department.Faculty.Name,
        t.PositionId,
        t.Position.Name,
        t.Rate,
        t.Specialization,
        t.AcademicDegree,
        t.AcademicTitle,
        t.Phone,
        t.Email);

    protected override SortMap<Teacher> Sorting { get; } = new SortMap<Teacher>(defaultSort: "name")
        .Add("name", t => t.LastName + " " + t.FirstName + " " + t.MiddleName)
        .Add("departmentName", t => t.Department.Name)
        .Add("positionName", t => t.Position.Name)
        .Add("rate", t => t.Rate);

    protected override IQueryable<Teacher> Limit(IQueryable<Teacher> query, PermissionAccess access) =>
        scope.Limit(query, access);

    protected override IQueryable<Teacher> Filter(IQueryable<Teacher> query, TeacherQuery request)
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

        return request.PositionId is { } positionId ? query.Where(t => t.PositionId == positionId) : query;
    }

    protected override async Task<TeacherDto> CompleteDetailsAsync(
        TeacherDto item, CancellationToken cancellationToken)
    {
        async Task<bool> Covers(string permission) =>
            (await scope.CoveredAsync(permission, [item.Id], cancellationToken)).Contains(item.Id);

        var canReadFullCard = await Covers(PermissionNames.TeachersManage)
            || await scope.IsSelfAsync(item.Id, cancellationToken);

        return item with
        {
            Access = new TeacherAccessDto(
                canReadFullCard,
                await Covers(PermissionNames.TeachersDocumentsRead),
                await Covers(PermissionNames.TeachersDocumentsManage)),
            Personal = canReadFullCard ? await PersonalAsync(item.Id, cancellationToken) : null
        };
    }

    protected override void Apply(Teacher entity, TeacherRequest request)
    {
        entity.LastName = request.LastName.Trim();
        entity.FirstName = request.FirstName.Trim();
        entity.MiddleName = request.MiddleName.TrimToNull();
        entity.BirthDate = request.BirthDate;
        entity.Gender = request.Gender;
        entity.NationalityId = request.NationalityId;
        entity.Address = request.Address.TrimToNull();
        entity.Phone = request.Phone.TrimToNull();
        entity.Email = request.Email.TrimToNull();
        entity.MaritalStatus = request.MaritalStatus.TrimToNull();
        entity.ChildrenCount = request.ChildrenCount;
        entity.DepartmentId = request.DepartmentId;
        entity.PositionId = request.PositionId;
        entity.Rate = request.Rate;
        entity.Specialization = request.Specialization.TrimToNull();
        entity.AcademicDegree = request.AcademicDegree.TrimToNull();
        entity.AcademicTitle = request.AcademicTitle.TrimToNull();
    }

    /// <summary>
    /// Documents go together with the teacher. Lessons, assignments, grades and an account keep the
    /// record.
    /// </summary>
    protected override async Task RemoveDependentsAsync(Teacher entity, CancellationToken cancellationToken) =>
        Db.RemoveRange(await Db.TeacherDocuments
            .Where(d => d.TeacherId == entity.Id)
            .ToListAsync(cancellationToken));

    private Task<TeacherPersonalDto> PersonalAsync(int id, CancellationToken cancellationToken) =>
        Db.Teachers
            .Where(t => t.Id == id)
            .Select(t => new TeacherPersonalDto(
                t.BirthDate,
                t.Gender,
                t.NationalityId,
                t.Nationality!.Name,
                t.Address,
                t.MaritalStatus,
                t.ChildrenCount))
            .FirstAsync(cancellationToken);
}
