namespace UniversityManagement.Api.Data.Audit;

public record AuditChange(string Name, object? OldValue, object? NewValue);
