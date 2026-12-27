using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Information;
using UniversityManagement.Api.Entities.Information;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Information;

/// <summary>The list never reads the files themselves. Newest first, unless sorted otherwise.</summary>
public class NormativeDocumentService(AppDbContext db, ICurrentAccess current)
    : ReadService<NormativeDocument, NormativeDocumentDto, PageRequest>(db)
{
    protected override Expression<Func<NormativeDocument, NormativeDocumentDto>> Projection =>
        d => new NormativeDocumentDto(
            d.Id, d.Title, d.Description, d.FileName, d.ContentType, d.Size, d.CreatedAt, d.UpdatedAt);

    protected override SortMap<NormativeDocument> Sorting { get; } =
        new SortMap<NormativeDocument>(defaultSort: "createdAt", defaultDescending: true)
            .Add("createdAt", d => d.CreatedAt)
            .Add("title", d => d.Title);

    protected override IQueryable<NormativeDocument> Filter(
        IQueryable<NormativeDocument> query, PageRequest request) =>
        string.IsNullOrWhiteSpace(request.Search)
            ? query
            : query.Where(d => d.Title.Contains(request.Search)
                || d.Description!.Contains(request.Search)
                || d.FileName.Contains(request.Search));

    protected override Task<IReadOnlyList<NormativeDocumentDto>> CompleteAsync(
        IReadOnlyList<NormativeDocumentDto> items, CancellationToken cancellationToken)
    {
        if (current.User?.Find(PermissionNames.AnnouncementsManage) is { All: true })
        {
            items = items.Select(d => d with { Actions = RecordActionsDto.Full }).ToList();
        }

        return Task.FromResult(items);
    }

    public async Task<StoredFile> GetFileAsync(int id, CancellationToken cancellationToken) =>
        await Db.NormativeDocuments
            .Where(d => d.Id == id)
            .Select(d => new StoredFile(d.Content, d.ContentType, d.FileName))
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw AppException.NotFound();
}
