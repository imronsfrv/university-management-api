using Microsoft.EntityFrameworkCore;
using university_schedule_api.Data.Audit;
using university_schedule_api.Data.Lifecycle;

namespace university_schedule_api.Extensions;

public static class DbContextOptionsExtensions
{
    /// <summary>The order matters: the audit log must see a removal already turned into a soft delete.</summary>
    public static DbContextOptionsBuilder AddAppInterceptors(
        this DbContextOptionsBuilder options, EntityLifecycleInterceptor lifecycle, AuditInterceptor? audit) =>
        audit is null ? options.AddInterceptors(lifecycle) : options.AddInterceptors(lifecycle, audit);
}
