using System.Linq.Expressions;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Audit;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Audit;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Options.Audit;

namespace UniversityManagement.Api.Services.Audit;

/// <summary>Reading the audit log. It is written by the interceptor and never changed.</summary>
public class AuditService(AppDbContext db, IOptions<AuditOptions> options, TimeProvider time) : IAuditService
{
    public async Task<PagedResult<AuditDto>> GetPageAsync(AuditQuery query, CancellationToken cancellationToken)
    {
        var logs = Filter(db.AuditLogs.AsNoTracking(), query);
        var matches = EntryFilter(query);
        if (matches is not null)
        {
            logs = logs.Where(l => l.Entries.AsQueryable().Any(matches));
        }

        // The ids grow with time, so they order the log and use its primary key.
        var ordered = query.Descending ? logs.OrderByDescending(l => l.Id) : logs.OrderBy(l => l.Id);
        var page = await ordered.ToPagedResultAsync(query, Projection(matches ?? (e => true)), cancellationToken);

        return new PagedResult<AuditDto>(
            page.Items.Select(ToDto).ToList(), page.Page, page.PageSize, page.TotalCount);
    }

    public async Task<AuditDto> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        ToDto(await db.AuditLogs.AsNoTracking().Where(l => l.Id == id).Select(Projection(e => true))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw AppException.NotFound());

    private IQueryable<AuditLog> Filter(IQueryable<AuditLog> logs, AuditQuery query)
    {
        if (query.UserId is { } userId)
        {
            logs = logs.Where(l => l.UserId == userId);
        }

        var (from, before) = AuditPeriodRange.Of(
            query, time.GetUtcNow(), TimeZoneInfo.FindSystemTimeZoneById(options.Value.TimeZone));
        if (from is not null)
        {
            logs = logs.Where(l => l.CreatedAt >= from);
        }

        if (before is not null)
        {
            logs = logs.Where(l => l.CreatedAt < before);
        }

        return logs;
    }

    /// <summary>
    /// The filters about objects, which must all match one and the same object; null without them.
    /// A save is listed if it has such an object, and only those objects are shown in it.
    /// </summary>
    private static Expression<Func<AuditLogEntry, bool>>? EntryFilter(AuditQuery query)
    {
        var target = query.TargetUserId;
        var operation = (AuditOperation?)query.OperationId;
        var name = string.IsNullOrWhiteSpace(query.EntityName) ? null : query.EntityName;
        var entityId = query.EntityId;
        if (target is null && query.OperationId is null && name is null && entityId is null)
        {
            return null;
        }

        // A number outside of the operations matches nothing, not a truncated one.
        if (query.OperationId is < byte.MinValue or > byte.MaxValue)
        {
            return e => false;
        }

        return e => (target == null || e.TargetUserId == target)
            && (operation == null || e.Operation == operation)
            && (name == null || e.EntityName == name)
            && (entityId == null || e.EntityId == entityId);
    }

    private static Expression<Func<AuditLog, Row>> Projection(Expression<Func<AuditLogEntry, bool>> shown) =>
        l => new Row(
            l.Id,
            l.UserId,
            l.IpAddress,
            l.CreatedAt,
            l.Entries.AsQueryable().Where(shown).OrderBy(e => e.Id)
                .Select(e => new EntryRow(e.Operation, e.EntityName, e.EntityId, e.Changes))
                .ToList());

    private static AuditDto ToDto(Row row) => new(
        row.Id,
        row.UserId,
        row.IpAddress,
        row.CreatedAt,
        row.Entries
            .Select(e => new AuditLogEntryDto(
                (int)e.Operation,
                e.EntityName,
                e.EntityId,
                JsonSerializer.Deserialize<List<AuditValueDto>>(e.Changes, JsonSerializerOptions.Web)!))
            .ToList());

    private sealed record Row(int Id, int? UserId, string? IpAddress, DateTime CreatedAt, List<EntryRow> Entries);

    private sealed record EntryRow(AuditOperation Operation, string EntityName, int? EntityId, string Changes);
}
