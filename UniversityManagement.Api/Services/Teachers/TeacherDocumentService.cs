using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Teachers;
using UniversityManagement.Api.Entities.Teachers;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Teachers;

/// <summary>Reading documents. The list never reads the scans themselves.</summary>
public class TeacherDocumentService(AppDbContext db, TeacherScope scope)
    : ReadService<TeacherDocument, TeacherDocumentDto, TeacherDocumentQuery>(db)
{
    protected override Expression<Func<TeacherDocument, TeacherDocumentDto>> Projection =>
        d => new TeacherDocumentDto(
            d.Id,
            d.TeacherId,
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

    protected override SortMap<TeacherDocument> Sorting { get; } = new SortMap<TeacherDocument>()
        .Add("documentType", d => d.DocumentType)
        .Add("issuedOn", d => d.IssuedOn);

    protected override IQueryable<TeacherDocument> Scope(IQueryable<TeacherDocument> query)
    {
        var teachers = scope.Granted;
        return query.Where(d => teachers.Any(t => t.Id == d.TeacherId));
    }

    protected override IQueryable<TeacherDocument> Filter(
        IQueryable<TeacherDocument> query, TeacherDocumentQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(d => d.DocumentType.Contains(request.Search) || d.Number!.Contains(request.Search));
        }

        return request.TeacherId is { } teacherId ? query.Where(d => d.TeacherId == teacherId) : query;
    }

    protected override async Task<IReadOnlyList<TeacherDocumentDto>> CompleteAsync(
        IReadOnlyList<TeacherDocumentDto> items, CancellationToken cancellationToken)
    {
        var editable = await scope.CoveredAsync(
            PermissionNames.TeachersDocumentsManage,
            items.Select(i => i.TeacherId).Distinct().ToList(),
            cancellationToken);

        return items
            .Select(i => editable.Contains(i.TeacherId) ? i with { Actions = RecordActionsDto.Full } : i)
            .ToList();
    }

    public async Task<StoredFile> GetFileAsync(int id, CancellationToken cancellationToken) =>
        await Scope(Db.TeacherDocuments)
            .Where(d => d.Id == id && d.Content != null)
            .Select(d => new StoredFile(d.Content!, d.ContentType!, d.FileName!))
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw AppException.NotFound();
}
