using university_schedule_api.DTOs.Audit;
using university_schedule_api.Enums;
using university_schedule_api.Exceptions;

namespace university_schedule_api.Services.Audit;

/// <summary>How the interface shows each operation.</summary>
public static class AuditOperationTypes
{
    public static IReadOnlyList<AuditOperationTypeDto> All { get; } =
    [
        new("Добавление", (int)AuditOperation.Added, "#2e7d32"),
        new("Изменение", (int)AuditOperation.Modified, "#ed6c02"),
        new("Удаление", (int)AuditOperation.Deleted, "#d32f2f")
    ];

    public static AuditOperationTypeDto ById(int id) =>
        All.FirstOrDefault(t => t.Key == id) ?? throw AppException.NotFound();
}
