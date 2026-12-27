using UniversityManagement.Api.DTOs.Audit;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Exceptions;

namespace UniversityManagement.Api.Services.Audit;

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
