namespace UniversityManagement.Api.DTOs.Audit;

/// <summary><c>Key</c> is the <c>operationId</c> of the log entries.</summary>
public record AuditOperationTypeDto(string Name, int Key, string Color);
