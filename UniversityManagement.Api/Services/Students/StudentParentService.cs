using System.Linq.Expressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Students;

/// <summary>Parents and guardians; covered by the same permissions as the card of their student.</summary>
public class StudentParentService(
    AppDbContext db, IValidator<StudentParentRequest> validator, ICurrentAccess current, StudentScope scope)
    : ResourceService<StudentParent, StudentParentDto, StudentParentQuery, StudentParentRequest>(
        db, validator, current)
{
    protected override string ManagePermission => PermissionNames.StudentsManage;

    protected override Expression<Func<StudentParent, StudentParentDto>> Projection => p => new StudentParentDto(
        p.Id,
        p.StudentId,
        p.LastName,
        p.FirstName,
        p.MiddleName,
        p.Relationship,
        p.Address,
        p.Phone,
        p.Email);

    protected override SortMap<StudentParent> Sorting { get; } = new SortMap<StudentParent>()
        .Add("lastName", p => p.LastName);

    protected override IQueryable<StudentParent> Limit(IQueryable<StudentParent> query, PermissionAccess access)
    {
        var students = scope.Limit(Db.Students, access);
        return query.Where(p => students.Any(s => s.Id == p.StudentId));
    }

    protected override IQueryable<StudentParent> Filter(
        IQueryable<StudentParent> query, StudentParentQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(p => (p.LastName + " " + p.FirstName + " " + p.MiddleName).Contains(request.Search));
        }

        return request.StudentId is { } studentId ? query.Where(p => p.StudentId == studentId) : query;
    }

    protected override void Apply(StudentParent entity, StudentParentRequest request)
    {
        entity.StudentId = request.StudentId;
        entity.LastName = request.LastName.Trim();
        entity.FirstName = request.FirstName.Trim();
        entity.MiddleName = request.MiddleName.TrimToNull();
        entity.Relationship = request.Relationship.Trim();
        entity.Address = request.Address.TrimToNull();
        entity.Phone = request.Phone.TrimToNull();
        entity.Email = request.Email.TrimToNull();
    }

    protected override Task CheckAsync(StudentParent parent, CancellationToken cancellationToken)
    {
        var entry = Db.Entry(parent);
        return entry.State == EntityState.Modified && entry.Property(p => p.StudentId).IsModified
            ? throw FieldError.For("StudentId", "Родителя нельзя перенести к другому студенту")
            : Task.CompletedTask;
    }
}
