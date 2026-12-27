using System.Linq.Expressions;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Dictionaries;

/// <summary>Read only: the program itself relies on these statuses.</summary>
public class StudentStatusService(AppDbContext db) : ReadService<StudentStatus, NamedItemDto, PageRequest>(db)
{
    protected override Expression<Func<StudentStatus, NamedItemDto>> Projection => s => new NamedItemDto(s.Id, s.Name);

    protected override SortMap<StudentStatus> Sorting { get; } = new SortMap<StudentStatus>().Add("name", s => s.Name);

    protected override IQueryable<StudentStatus> Filter(IQueryable<StudentStatus> query, PageRequest request) =>
        string.IsNullOrWhiteSpace(request.Search) ? query : query.Where(s => s.Name.Contains(request.Search));
}
