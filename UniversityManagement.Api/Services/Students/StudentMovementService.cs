using System.Linq.Expressions;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Students;

/// <summary>Reading the orders. Newest first, unless sorted otherwise.</summary>
public class StudentMovementService(AppDbContext db, StudentScope scope)
    : ReadService<StudentMovement, StudentMovementDto, StudentMovementQuery>(db)
{
    protected override Expression<Func<StudentMovement, StudentMovementDto>> Projection =>
        m => new StudentMovementDto(
            m.Id,
            m.StudentId,
            (m.Student.LastName + " " + m.Student.FirstName + " " + m.Student.MiddleName).Trim(),
            m.Type,
            m.OrderNumber,
            m.Date,
            m.Reason,
            m.GroupId,
            m.Group.Name,
            m.PreviousGroupId,
            m.PreviousGroup!.Name);

    protected override SortMap<StudentMovement> Sorting { get; } =
        new SortMap<StudentMovement>(defaultSort: "date", defaultDescending: true)
            .Add("date", m => m.Date)
            .Add("orderNumber", m => m.OrderNumber);

    protected override IQueryable<StudentMovement> Scope(IQueryable<StudentMovement> query)
    {
        var students = scope.Granted;
        return query.Where(m => students.Any(s => s.Id == m.StudentId));
    }

    protected override IQueryable<StudentMovement> Filter(
        IQueryable<StudentMovement> query, StudentMovementQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(m => m.OrderNumber.Contains(request.Search));
        }

        if (request.StudentId is { } studentId)
        {
            query = query.Where(m => m.StudentId == studentId);
        }

        return request.Type is { } type ? query.Where(m => m.Type == type) : query;
    }

    /// <summary>An order may be corrected, never deleted.</summary>
    protected override async Task<IReadOnlyList<StudentMovementDto>> CompleteAsync(
        IReadOnlyList<StudentMovementDto> items, CancellationToken cancellationToken)
    {
        var editable = await scope.CoveredAsync(
            PermissionNames.StudentsManage, items.Select(i => i.StudentId).Distinct().ToList(), cancellationToken);

        return items
            .Select(i => editable.Contains(i.StudentId) ? i with { Actions = new RecordActionsDto(true, false) } : i)
            .ToList();
    }
}
