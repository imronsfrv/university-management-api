using System.Text.Json;

namespace university_schedule_api.DTOs.Audit;

/// <summary>A changed field; the values keep their JSON type.</summary>
public record AuditValueDto(string Name, JsonElement? OldValue, JsonElement? NewValue);
