namespace university_schedule_api.DTOs.Audit;

public record AuditLogEntryDto(
    int OperationId, string EntityName, int? EntityId, IReadOnlyList<AuditValueDto> Data);
