using System.Linq.Expressions;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using university_schedule_api.Data;
using university_schedule_api.DTOs.Audit;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Entities.Audit;
using university_schedule_api.Enums;
using university_schedule_api.Exceptions;
using university_schedule_api.Extensions;
using university_schedule_api.Options.Audit;

namespace university_schedule_api.Services.Audit;

/// <summary>Reading the audit log. It is written by the interceptor and never changed.</summary>
public class AuditService(AppDbContext db, IOptions<AuditOptions> options, TimeProvider time) : IAuditService
{
    public async Task<PagedResult<AuditDto>> GetPageAsync(AuditQuery query, CancellationToken cancellationToken)
    {
        var logs = Filter(db.AuditLogs.AsNoTracking(), query);
        // The ids grow with time, so they order the log and use its primary key.
        var ordered = query.Descending ? logs.OrderByDescending(l => l.Id) : logs.OrderBy(l => l.Id);
        var page = await ordered.ToPagedResultAsync(query, Projection, cancellationToken);

        return new PagedResult<AuditDto>(
            page.Items.Select(ToDto).ToList(), page.Page, page.PageSize, page.TotalCount);
    }

    public async Task<AuditDto> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        ToDto(await db.AuditLogs.AsNoTracking().Where(l => l.Id == id).Select(Projection)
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

        return FilterByEntry(logs, query);
    }

    /// <summary>The filters about objects must all match one and the same object of the save.</summary>
    private static IQueryable<AuditLog> FilterByEntry(IQueryable<AuditLog> logs, AuditQuery query)
    {
        var target = query.TargetUserId;
        var operation = (AuditOperation?)query.OperationId;
        var name = string.IsNullOrWhiteSpace(query.EntityName) ? null : query.EntityName;
        var entityId = query.EntityId;
        if (target is null && operation is null && name is null && entityId is null)
        {
            return logs;
        }

        // A number outside of the operations matches nothing, not a truncated one.
        if (query.OperationId is { } number && (number < byte.MinValue || number > byte.MaxValue))
        {
            return logs.Where(l => false);
        }

        return logs.Where(l => l.Entries.Any(e =>
            (target == null || e.TargetUserId == target)
            && (operation == null || e.Operation == operation)
            && (name == null || e.EntityName == name)
            && (entityId == null || e.EntityId == entityId)));
    }

    private static readonly Expression<Func<AuditLog, Row>> Projection = l => new Row(
        l.Id,
        l.UserId,
        l.IpAddress,
        l.CreatedAt,
        l.Entries.OrderBy(e => e.Id)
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
