using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.Authorization;
using university_schedule_api.Data;
using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Students;
using university_schedule_api.Entities.Students;
using university_schedule_api.Exceptions;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Services.Students;

/// <summary>Reading documents. The list never reads the scans themselves.</summary>
public class StudentDocumentService(AppDbContext db, StudentScope scope)
    : ReadService<StudentDocument, StudentDocumentDto, StudentDocumentQuery>(db)
{
    protected override Expression<Func<StudentDocument, StudentDocumentDto>> Projection =>
        d => new StudentDocumentDto(
            d.Id,
            d.StudentId,
            d.DocumentType,
            d.Series,
            d.Number,
            d.IssuedOn,
            d.IssuedBy,
            d.EducationTypeId,
            d.EducationType!.Name,
            d.Institution,
            d.FileName,
            d.ContentType,
            d.Size);

    protected override SortMap<StudentDocument> Sorting { get; } = new SortMap<StudentDocument>()
        .Add("documentType", d => d.DocumentType)
        .Add("issuedOn", d => d.IssuedOn);

    protected override IQueryable<StudentDocument> Scope(IQueryable<StudentDocument> query)
    {
        var students = scope.Granted;
        return query.Where(d => students.Any(s => s.Id == d.StudentId));
    }

    protected override IQueryable<StudentDocument> Filter(
        IQueryable<StudentDocument> query, StudentDocumentQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(d => d.DocumentType.Contains(request.Search) || d.Number!.Contains(request.Search));
        }

        return request.StudentId is { } studentId ? query.Where(d => d.StudentId == studentId) : query;
    }

    protected override async Task<IReadOnlyList<StudentDocumentDto>> CompleteAsync(
        IReadOnlyList<StudentDocumentDto> items, CancellationToken cancellationToken)
    {
        var editable = await scope.CoveredAsync(
            PermissionNames.StudentsDocumentsManage,
            items.Select(i => i.StudentId).Distinct().ToList(),
            cancellationToken);

        return items
            .Select(i => editable.Contains(i.StudentId) ? i with { Actions = RecordActionsDto.Full } : i)
            .ToList();
    }

    public async Task<StoredFile> GetFileAsync(int id, CancellationToken cancellationToken) =>
        await Scope(Db.StudentDocuments)
            .Where(d => d.Id == id && d.Content != null)
            .Select(d => new StoredFile(d.Content!, d.ContentType!, d.FileName!))
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw AppException.NotFound();
}
