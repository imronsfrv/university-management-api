using System.Linq.Expressions;
using FluentValidation;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Information;
using UniversityManagement.Api.Entities.Information;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Information;

/// <summary>Newest first, unless the request sorts otherwise.</summary>
public class AnnouncementService(AppDbContext db, IValidator<AnnouncementRequest> validator, ICurrentAccess current)
    : ResourceService<Announcement, AnnouncementDto, PageRequest, AnnouncementRequest>(db, validator, current)
{
    protected override string ManagePermission => PermissionNames.AnnouncementsManage;

    protected override Expression<Func<Announcement, AnnouncementDto>> Projection =>
        a => new AnnouncementDto(a.Id, a.Title, a.Text, a.CreatedAt, a.UpdatedAt);

    protected override SortMap<Announcement> Sorting { get; } =
        new SortMap<Announcement>(defaultSort: "createdAt", defaultDescending: true)
            .Add("createdAt", a => a.CreatedAt)
            .Add("title", a => a.Title);

    protected override IQueryable<Announcement> Filter(IQueryable<Announcement> query, PageRequest request) =>
        string.IsNullOrWhiteSpace(request.Search)
            ? query
            : query.Where(a => a.Title.Contains(request.Search) || a.Text.Contains(request.Search));

    protected override void Apply(Announcement entity, AnnouncementRequest request)
    {
        entity.Title = request.Title.Trim();
        entity.Text = request.Text.Trim();
    }
}
