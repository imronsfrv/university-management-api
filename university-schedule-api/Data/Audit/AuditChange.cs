namespace university_schedule_api.Data.Audit;

public record AuditChange(string Name, object? OldValue, object? NewValue);
